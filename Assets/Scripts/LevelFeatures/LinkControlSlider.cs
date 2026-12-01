using UnityEngine;

// De AI / Simplify a bit

public class LinkControlSlider : RewindableBase, IInteractible
{
    [SerializeField] int linkNum;

    [SerializeField] GameObject slider;

    [SerializeField] GameObject frame;

    [SerializeField] Transform playerPosition;
    [SerializeField] Transform cameraPosition;

    [SerializeField] float sliderMoveDuration = 0.15f;
    [SerializeField] float interactionMoveDuration = 0.25f;

    Renderer[] frameRenderers = System.Array.Empty<Renderer>();

    GameObject player;
    PlayerCamera playerCamera;
    PlayerActions playerActions;
    PlayerMovement playerMovement;
    Rigidbody rb;
    Collider[] playerColliders = System.Array.Empty<Collider>();

    Vector3 sliderBasePosition;
    Vector3 sliderTargetPosition;
    Vector3 sliderVelocity;
    Vector3 playerTargetPosition;
    Vector3 playerStartPosition;
    float playerMoveElapsed;
    Vector3 cameraTargetPosition;
    Vector3 cameraStartPosition;
    Quaternion cameraTargetRotation;
    Quaternion cameraStartRotation;
    float cameraMoveElapsed;
    bool movingPlayerToInteraction;
    bool movingCameraToInteraction;
    PlayerInputHandler input;
    bool interacting;

    readonly System.Collections.Generic.List<Vector3> sliderTimesteps = new();

    void Awake()
    {
        if (frame == null) frame = FindFrame();
        if (frame != null) frameRenderers = frame.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in frameRenderers) r.enabled = false;

        input = PlayerInputHandler.Instance;
        playerCamera = FindFirstObjectByType<PlayerCamera>();
        playerActions = FindFirstObjectByType<PlayerActions>();
        playerMovement = FindFirstObjectByType<PlayerMovement>();

        player = playerMovement.gameObject;
        rb = player.GetComponent<Rigidbody>();
        playerColliders = player.GetComponentsInChildren<Collider>(true);

        sliderBasePosition = slider.transform.localPosition;
        sliderTargetPosition = slider.transform.localPosition;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (interacting && input != null)
        {
            input.GravityControlPerformed += OnGravityControl;
            input.GravityReleasePerformed += OnGravityRelease;
        }

        GravityController.Instance.GravLinksChanged += OnGravLinksChanged;
    }

    protected override void OnDisable()
    {
        if (input != null)
        {
            input.GravityControlPerformed -= OnGravityControl;
            input.GravityReleasePerformed -= OnGravityRelease;
        }
        base.OnDisable();

        GravityController.Instance.GravLinksChanged -= OnGravLinksChanged;
    }

    void Update()
    {
        if (slider != null)
        {
            slider.transform.localPosition = Vector3.SmoothDamp(
                slider.transform.localPosition,
                sliderTargetPosition,
                ref sliderVelocity,
                Mathf.Max(sliderMoveDuration, 0.01f));
        }

        float moveDuration = Mathf.Max(interactionMoveDuration, 0.01f);

        if (movingPlayerToInteraction)
        {
            playerMoveElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(playerMoveElapsed / moveDuration);
            float easedProgress = progress * progress * (3f - 2f * progress);

            player.transform.position = Vector3.Lerp(
                playerStartPosition,
                playerTargetPosition,
                easedProgress);

            if (progress >= 1f)
                movingPlayerToInteraction = false;
        }

        if (movingCameraToInteraction)
        {
            cameraMoveElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(cameraMoveElapsed / moveDuration);
            float easedProgress = progress * progress * (3f - 2f * progress);

            playerCamera.transform.position = Vector3.Lerp(
                cameraStartPosition,
                cameraTargetPosition,
                easedProgress);

            playerCamera.transform.rotation = Quaternion.Slerp(
                cameraStartRotation,
                cameraTargetRotation,
                easedProgress);

            if (progress >= 1f)
            {
                playerCamera.transform.position = cameraTargetPosition;
                playerCamera.SetRotation(cameraTargetRotation);
                movingCameraToInteraction = false;
            }
        }

        // Enable frame constantly while interacting
        if (!interacting) return;

        foreach (Renderer renderer in frameRenderers)
        {
            renderer.enabled = true;
        }
    }

    public void StartInteract()
    {
        if (interacting) return;
        interacting = true;

        // Disabled movement and other controls
        playerCamera.enabled = false;
        playerMovement.enabled = false;
        playerActions.enabled = false;
        
        rb.isKinematic = true;

        foreach (Collider playerCollider in playerColliders)
            playerCollider.enabled = false;

        // Smoothly move to the interaction position
        playerStartPosition = player.transform.position;
        playerTargetPosition = playerPosition.position;
        playerMoveElapsed = 0f;
        movingPlayerToInteraction = true;

        cameraStartPosition = playerCamera.transform.position;
        cameraTargetPosition = cameraPosition.position;
        cameraStartRotation = playerCamera.transform.rotation;
        cameraTargetRotation = cameraPosition.rotation;
        cameraMoveElapsed = 0f;
        movingCameraToInteraction = true;
        
        // Enable new controls
        input.GravityControlPerformed += OnGravityControl;
        input.GravityReleasePerformed += OnGravityRelease;
    }

    public void EndInteract()
    {
        interacting = false;

        // Disable new controls
        input.GravityControlPerformed -= OnGravityControl;
        input.GravityReleasePerformed -= OnGravityRelease;

        // Enable movement and other controls
        playerCamera.enabled = true;
        playerMovement.enabled = true;
        playerActions.enabled = true;
        rb.isKinematic = false;

        foreach (Collider playerCollider in playerColliders)
            playerCollider.enabled = true;

        // Disable frame once
        foreach (Renderer renderer in frameRenderers)
        {
            renderer.enabled = false;
        }
    }

    void OnGravityControl(float direction)
    {
        GravityMode mode = direction > 0f ? GravityMode.Push : GravityMode.Pull;
        GravityController.Instance.SetLinkMode(linkNum, mode);
    }

    void OnGravityRelease()
    {
        GravityController.Instance.SetLinkMode(linkNum, GravityMode.None);
    }

    void SetSliderMode(GravityMode mode)
    {
        if (slider == null) return;

        float xOffset = mode switch
        {
            GravityMode.Push =>- 0.25f,
            GravityMode.Pull => 0.25f,
            _ => 0f
        };

        sliderTargetPosition = new Vector3(
            sliderBasePosition.x + xOffset,
            sliderBasePosition.y,
            sliderBasePosition.z);
    }

    void OnGravLinksChanged()
    {
        GravityController gravityController = GravityController.Instance;
        if (gravityController != null && linkNum >= 0 && linkNum < gravityController.gravLinks.Length)
            SetSliderMode(gravityController.gravLinks[linkNum].mode);
    }

    public override void OnStoreTimestep()
    {
        if (slider != null)
            sliderTimesteps.Add(slider.transform.localPosition);
    }

    public override void OnRewindTimestep(int steps)
    {
        if (slider == null || sliderTimesteps.Count == 0) return;

        Vector3 position;
        if (sliderTimesteps.Count > steps)
        {
            int lastIndex = sliderTimesteps.Count - steps;
            position = sliderTimesteps[lastIndex];
            while (sliderTimesteps.Count > lastIndex + 1)
                sliderTimesteps.RemoveAt(sliderTimesteps.Count - 1);
            sliderTimesteps.RemoveAt(lastIndex);
        }
        else
        {
            position = sliderTimesteps[0];
            sliderTimesteps.Clear();
        }

        sliderTargetPosition = position;
    }

    public void SetFrame(Color color, bool visible)
    {
        foreach (Renderer r in frameRenderers)
        {
            r.material.color = color;
            r.material.SetColor("_EmissionColor", color * 1.5f);
            r.enabled = visible;
        }
    }

    GameObject FindFrame()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child != transform && child.CompareTag("Frame"))
                return child.gameObject;
        }
        return null;
    }
}
