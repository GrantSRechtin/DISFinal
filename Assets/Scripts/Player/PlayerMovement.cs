using UnityEngine;

/// <summary>
/// Rigidbody-based ball movement. Reads intent from PlayerInputHandler,
/// never touches the Input System directly.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private PlayerCamera playerCamera;

    [Header("Movement")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float accelerationRate = 20f;
    [SerializeField] private float decelerationRate = 25f;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpPower = 0.75f;
    [SerializeField] private float gravityPower = 10f;

    private Rigidbody rb;
    private bool jumpRequested;
    internal bool IsGrounded => OnGround();
    internal bool HasMovementInput => input.Move.sqrMagnitude > 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        input.JumpPressed += RequestJump;
    }

    private void OnDisable()
    {
        input.JumpPressed -= RequestJump;
    }

    private void RequestJump()
    {
        jumpRequested = true;
    }

    private void FixedUpdate()
    {
        ApplyMovement();
        ApplyJump();
    }

    private void ApplyMovement() // AI Assisted - Somewhat Understood
    {
        // current version is ai
        Vector2 moveInput = Vector2.ClampMagnitude(input.Move, 1f);
        Vector3 inputDirection = playerCamera.GetDirection() * new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 horizontalVelocity = new(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (inputDirection.sqrMagnitude > 0f)
        {
            Vector3 targetVelocity = inputDirection * speed;
            bool slowingDown = horizontalVelocity.sqrMagnitude > targetVelocity.sqrMagnitude
                || Vector3.Dot(horizontalVelocity, targetVelocity) < horizontalVelocity.sqrMagnitude;
            float accelerationLimit = slowingDown ? decelerationRate : accelerationRate;
            Vector3 controlledVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                targetVelocity,
                accelerationLimit * Time.fixedDeltaTime);
            rb.AddForce(
                (controlledVelocity - horizontalVelocity) / Time.fixedDeltaTime,
                ForceMode.Acceleration);
        }
        else if (OnGround())
        {
            Vector3 deceleration = -horizontalVelocity / Time.fixedDeltaTime;
            rb.AddForce(Vector3.ClampMagnitude(deceleration, decelerationRate), ForceMode.Acceleration);
        }

        rb.AddForce(Vector3.down * gravityPower, ForceMode.Acceleration);
    }

    private void ApplyJump()
    {
        if (!jumpRequested) return;
        jumpRequested = false;

        if (OnGround()) rb.AddForce(jumpPower * Vector3.up, ForceMode.Impulse);
    }

    private bool OnGround()
    {
        Vector3 overlapBoxCenter = transform.position + (Vector3.down * .1f);
        Vector3 size = new(0.5f,0.125f,0.5f);
        Collider[] groundColliders = Physics.OverlapBox(overlapBoxCenter, size);

        if (groundColliders.Length > 1) return IsGroundPresentAndNotHeld(groundColliders);
        else return false;
    }

    private bool IsGroundPresentAndNotHeld(Collider[] groundColliders)
    {
        foreach (Collider collider in groundColliders)
        {
            IHoldable holdable = collider.gameObject.GetComponentInParent<IHoldable>();

            if (holdable != null && holdable.IsHeld) return false;
        }
        return true;
    }
}