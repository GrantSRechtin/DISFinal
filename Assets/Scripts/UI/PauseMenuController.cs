using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour // AI Generated script using Copilot in VS Code
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject crosshair;

    PlayerInputHandler input;
    private bool isPaused = false;

    private void Awake()
    {
        input = FindFirstObjectByType<PlayerInputHandler>();

        if (crosshair == null)
        {
            Crosshair crosshairComponent = FindFirstObjectByType<Crosshair>();
            if (crosshairComponent != null) crosshair = FindFirstObjectByType<Crosshair>().gameObject;
        }
    }

    private void OnEnable()
    {
        if (input == null)
            input = FindFirstObjectByType<PlayerInputHandler>();

        if (input != null)
            input.PausePerformed += OnPause;
    }

    private void OnDisable()
    {
        if (input != null)
            input.PausePerformed -= OnPause;
    }

    private void Start()
    {
        pauseMenu.SetActive(false);
        SetPaused(false);
    }

    private void OnPause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void PauseGame()
    {
        pauseMenu.SetActive(true);
        SetPaused(true);
        crosshair.SetActive(false);
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        SetPaused(false);
        crosshair.SetActive(true);
    }

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;

        Cursor.lockState = paused
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = paused;
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}