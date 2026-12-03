using UnityEngine;

/// <summary>
/// A physics object that can be selected, linked to a partner, and pulled toward
/// or pushed from it. Owns its own frame and forces.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class DynamicGravitizable : SingleAnchorGravitizable, IHoldable
{
    [Header("Gravity")]
    [SerializeField] float pushMultiplier = -0.625f;
    [SerializeField] float minForce = 5f;
    [SerializeField] float rotationAlignmentStrength = 1f;
    [SerializeField] float rotationAlignmentDamping = 2f;
    [SerializeField] bool rotationalMicroAdjustments = true;

    Rigidbody rb;

    public bool IsHeld { get; set; }

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (LinkNums.Count <= 0 || IsTimeStopped || IsHeld) return;

        rb.AddForce(LinkForces(), ForceMode.Acceleration);
        if (rotationalMicroAdjustments) rb.AddTorque(RotationAlignmentTorque(), ForceMode.Acceleration);
    }

    // ---------------- Physics ----------------

    Vector3 RotationAlignmentTorque() // AI Assisted - Mostly Understood
    {
        Vector3 eulerAngles = rb.rotation.eulerAngles;
        Quaternion targetRotation = Quaternion.Euler(
            NearestRightAngle(eulerAngles.x),
            NearestRightAngle(eulerAngles.y),
            NearestRightAngle(eulerAngles.z));

        Quaternion rotationDelta = targetRotation * Quaternion.Inverse(rb.rotation);
        rotationDelta.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f)
        {
            angle = 360f - angle;
            axis = -axis;
        }

        Vector3 alignmentTorque = axis * (angle * Mathf.Deg2Rad * rotationAlignmentStrength);
        return alignmentTorque - rb.angularVelocity * rotationAlignmentDamping;
    }

    static float NearestRightAngle(float angle) => Mathf.Floor((angle + 45f) / 90f) * 90f;

    Vector3 LinkForces()
    {
        Vector3 totalForce = Vector3.zero;
        foreach(int linkNum in LinkNums)
        {
            Vector3 anchor = Partners[linkNum].GetAnchor(linkNum);
            GravityMode mode = Modes[linkNum];
            totalForce += CalculateForce(anchor, mode);
        }
        return totalForce; 
    }

    Vector3 CalculateForce(Vector3 targetPosition, GravityMode mode)
    {
        Vector3 direction = targetPosition - transform.position;

        float gravitationalForce = GravityController.Instance.gravitationalForce;
        Vector3 force = direction.normalized * gravitationalForce;

        if (mode == GravityMode.Push) force *= pushMultiplier;
        if (mode == GravityMode.None) force = Vector3.zero;

        return force;
    }

    // ----------------- Rewindable -----------------

    public override void OnTimeStarted()
    {
        rb.WakeUp();
        base.OnTimeStarted();
    }

    public override void OnTimeStopped()
    {
        rb.Sleep();
        base.OnTimeStopped();
    }

}