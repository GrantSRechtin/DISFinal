using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// The ONLY script that knows about the Input System.
/// Translates raw actions into game-meaningful values (polled) and events (pushed).
/// Runs early so every other script sees this frame's input.
/// </summary>
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(PlayerInput))]
public class PlayerInputHandler : MonoBehaviour
{
    // --- Continuous input: other scripts POLL these every frame ---
    internal Vector2 Move { get; private set; }
    internal Vector2 Look { get; private set; }

    // --- Discrete input: other scripts SUBSCRIBE to these ---
    internal event Action JumpPressed;
    internal event Action InteractPressed;
    internal event Action InteractReleased;
    internal event Action SelectPressed;
    internal event Action SelectReleased;
    internal event Action<float> GravityControlPerformed;
    internal event Action GravityReleasePerformed;
    internal event Action<int> ChangeCurrentLinkPerformed;
    internal event Action PausePerformed;
    internal event Action RestartPerformed;

    PlayerInput playerInput;
    InputAction moveAction, lookAction, jumpAction, interactAction, selectAction, gravityControlAction, gravityReleaseAction, changeCurrentLinkAction, pauseAction, restartAction;

    private static PlayerInputHandler _instance;

    internal static PlayerInputHandler Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PlayerInputHandler>();
            }
            return _instance;
        }
    }
    
    void Awake() // AI Assisted - Fully Understood
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        playerInput = GetComponent<PlayerInput>();
        var actions = playerInput.actions;

        moveAction              = actions.FindAction("Move", throwIfNotFound: true);
        lookAction              = actions.FindAction("Look", throwIfNotFound: true);
        jumpAction              = actions.FindAction("Jump", throwIfNotFound: true);
        interactAction          = actions.FindAction("Interact", throwIfNotFound: true);
        selectAction            = actions.FindAction("Select", throwIfNotFound: true);
        gravityControlAction    = actions.FindAction("GravityControl", throwIfNotFound: true);
        gravityReleaseAction    = actions.FindAction("GravityRelease", throwIfNotFound: true);
        changeCurrentLinkAction = actions.FindAction("CartridgeChange", throwIfNotFound: true);

        pauseAction             = actions.FindAction("Pause", throwIfNotFound: true);
        restartAction           = actions.FindAction("Restart", throwIfNotFound: true);
    }

    void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }

    void OnEnable() // AI Assisted - Fully Understood
    {
        jumpAction.performed              += OnJumpPerformed;
        interactAction.performed          += OnInteractPerformed;
        interactAction.canceled           += OnInteractReleased;
        selectAction.performed            += OnSelectPerformed;
        selectAction.canceled             += OnSelectReleased;
        gravityControlAction.performed    += OnGravityControlPerformed;
        gravityReleaseAction.performed    += OnGravityReleasePerformed;
        changeCurrentLinkAction.performed += OnChangeCurrentLinkPerformed;

        pauseAction.performed             += OnPausePerformed;
        restartAction.performed           += OnRestartPerformed;
    }

    void OnDisable() // AI Assisted - Fully Understood
    {
        jumpAction.performed              -= OnJumpPerformed;
        interactAction.performed          -= OnInteractPerformed;
        interactAction.canceled           -= OnInteractReleased;
        selectAction.performed            -= OnSelectPerformed;
        selectAction.canceled             -= OnSelectReleased;
        gravityControlAction.performed    -= OnGravityControlPerformed;
        gravityReleaseAction.performed    -= OnGravityReleasePerformed;
        changeCurrentLinkAction.performed -= OnChangeCurrentLinkPerformed;

        pauseAction.performed             -= OnPausePerformed;
        restartAction.performed           -= OnRestartPerformed;

        Move = Vector2.zero;
        Look = Vector2.zero;
    }

    void Update() // AI Assisted - Mostly Understood
    {
        Move = moveAction.ReadValue<Vector2>();
        Look = lookAction.ReadValue<Vector2>();
    }

    // AI Assisted From Here - Fully Understood
    void OnJumpPerformed(InputAction.CallbackContext _)            => JumpPressed?.Invoke();
    void OnInteractPerformed(InputAction.CallbackContext _)        => InteractPressed?.Invoke();
    void OnInteractReleased(InputAction.CallbackContext _)         => InteractReleased?.Invoke();
    void OnSelectPerformed(InputAction.CallbackContext _)          => SelectPressed?.Invoke();
    void OnSelectReleased(InputAction.CallbackContext _)           => SelectReleased?.Invoke();
    void OnGravityControlPerformed(InputAction.CallbackContext ctx)
    {
        float value = ctx.ReadValue<float>();
        if (Mathf.Approximately(value, 0f)) return;
        GravityControlPerformed?.Invoke(Mathf.Sign(value));
    }
    void OnGravityReleasePerformed(InputAction.CallbackContext _)  => GravityReleasePerformed?.Invoke();
    void OnChangeCurrentLinkPerformed(InputAction.CallbackContext ctx)
    {
        float cartridge = ctx.ReadValue<float>();
        ChangeCurrentLinkPerformed?.Invoke((int) cartridge-1);
    }
    void OnPausePerformed(InputAction.CallbackContext _)           => PausePerformed?.Invoke();
    void OnRestartPerformed(InputAction.CallbackContext _)
    {
        RestartPerformed?.Invoke();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    // --- Helpers so other systems (pause menu, cutscenes) never touch PlayerInput directly ---
    private void EnableGameplayInput() => playerInput.SwitchCurrentActionMap("Player");
    private void EnableUIInput()       => playerInput.SwitchCurrentActionMap("UI");
}