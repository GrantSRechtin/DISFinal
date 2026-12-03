using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(Rigidbody))]
public class Footsteps : MonoBehaviour // Base code was handwritten but has been overhauled by AI due to glitches.
{
    [SerializeField] AudioClip[] footstepSounds;
    [SerializeField] float distancePerStep = 1.5f;

    PlayerMovement playerMovement;
    Rigidbody body;
    Vector3 previousPosition;
    float distanceSinceLastStep;
    int nextFootstepIndex;
    bool wasGrounded;
    bool wasMovementInput;
    bool pendingStartStep;
    bool configurationValid = true;

    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        body = GetComponent<Rigidbody>();
        previousPosition = transform.position;
    }

    void Start()
    {
        if (footstepSounds == null)
            footstepSounds = System.Array.Empty<AudioClip>();

        footstepSounds = System.Array.FindAll(footstepSounds, sound => sound != null);
        if (footstepSounds.Length == 0)
        {
            Debug.LogError("Assign at least one footstep sound clip.", this);
            configurationValid = false;
        }

        if (distancePerStep <= 0f)
        {
            Debug.LogError("Footstep distance must be greater than zero.", this);
            configurationValid = false;
        }

        if (SoundFXManager.instance == null)
        {
            Debug.LogError("A SoundFXManager is required to play footstep sounds.", this);
            configurationValid = false;
        }
    }

    void Update()
    {
        Vector3 currentPosition = transform.position;
        Vector3 displacement = currentPosition - previousPosition;
        previousPosition = currentPosition;

        if (!configurationValid)
            return;

        bool isGrounded = IsWalkingGrounded();
        bool hasMovementInput = playerMovement.HasMovementInput;
        bool movementStarted = hasMovementInput && !wasMovementInput;
        wasMovementInput = hasMovementInput;

        if (movementStarted)
            pendingStartStep = true;

        if (!hasMovementInput)
        {
            distanceSinceLastStep = 0f;
            pendingStartStep = false;
            wasGrounded = isGrounded;
            return;
        }

        if (!isGrounded)
        {
            wasGrounded = false;
            return;
        }

        if (pendingStartStep)
        {
            distanceSinceLastStep = 0f;
            pendingStartStep = false;
            wasGrounded = true;
            PlayFootstep();
            return;
        }

        if (!wasGrounded)
        {
            wasGrounded = true;
            return;
        }

        displacement.y = 0f;
        distanceSinceLastStep += displacement.magnitude;
        if (distanceSinceLastStep < distancePerStep)
            return;

        distanceSinceLastStep = 0f;
        PlayFootstep();
    }

    void PlayFootstep()
    {
        AudioClip footstepSound = footstepSounds[nextFootstepIndex];
        nextFootstepIndex = (nextFootstepIndex + 1) % footstepSounds.Length;
        SoundFXManager.instance.Play2D(footstepSound, 0.07f);
    }

    bool IsWalkingGrounded() => playerMovement.IsGrounded && body.linearVelocity.y <= 0f;
}
