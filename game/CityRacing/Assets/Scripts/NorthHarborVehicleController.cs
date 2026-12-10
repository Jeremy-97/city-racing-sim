using UnityEngine;

/// <summary>First playable handling baseline for the fictional North Harbor Loop car.</summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class NorthHarborVehicleController : MonoBehaviour
{
    [Header("Wheel colliders")]
    [SerializeField] private WheelCollider frontLeft;
    [SerializeField] private WheelCollider frontRight;
    [SerializeField] private WheelCollider rearLeft;
    [SerializeField] private WheelCollider rearRight;
    [SerializeField] private Transform frontLeftVisual;
    [SerializeField] private Transform frontRightVisual;
    [SerializeField] private Transform rearLeftVisual;
    [SerializeField] private Transform rearRightVisual;

    [Header("Vehicle")]
    [SerializeField, Min(100f)] private float massKg = 1450f;
    [SerializeField, Min(0f)] private float engineTorqueNm = 320f;
    [SerializeField, Min(0f)] private float serviceBrakeTorqueNm = 2400f;
    [SerializeField, Min(0f)] private float handbrakeTorqueNm = 3600f;
    [SerializeField, Min(0f)] private float airDragCoefficient = 0.42f;
    [SerializeField, Min(0f)] private float rollingResistance = 0.015f;
    [SerializeField, Min(0f)] private float maxSteerAngle = 32f;
    [SerializeField, Min(0.1f)] private float highSpeedSteerLimit = 8f;
    [SerializeField, Min(0.1f)] private float steeringResponse = 5f;
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.42f, 0.05f);

    private Rigidbody body;
    private float steerInput;
    private float throttleInput;
    private float brakeInput;

    public float SpeedKph => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;
    public float SteeringInput => steerInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = massKg;
        body.centerOfMass = centerOfMassOffset;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void Update()
    {
        // Legacy axes keep the first prototype dependency-free: Horizontal/Vertical, Space, and R.
        steerInput = Mathf.MoveTowards(steerInput, Input.GetAxisRaw("Horizontal"), steeringResponse * Time.deltaTime);
        float vertical = Input.GetAxisRaw("Vertical");
        throttleInput = Mathf.Max(0f, vertical);
        brakeInput = Mathf.Max(0f, -vertical);

        if (Input.GetKeyDown(KeyCode.R))
            ResetUpright();

        UpdateWheelVisual(frontLeft, frontLeftVisual);
        UpdateWheelVisual(frontRight, frontRightVisual);
        UpdateWheelVisual(rearLeft, rearLeftVisual);
        UpdateWheelVisual(rearRight, rearRightVisual);
    }

    private void FixedUpdate()
    {
        float speedFactor = Mathf.InverseLerp(0f, 180f, SpeedKph);
        Vector3 velocity = body.linearVelocity;
        if (velocity.sqrMagnitude > 0.01f)
        {
            body.AddForce(-velocity * velocity.magnitude * airDragCoefficient, ForceMode.Force);
            Vector3 planarVelocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
            if (planarVelocity.sqrMagnitude > 0.01f)
                body.AddForce(-planarVelocity.normalized * massKg * 9.81f * rollingResistance, ForceMode.Force);
        }
        float steerLimit = Mathf.Lerp(maxSteerAngle, highSpeedSteerLimit, speedFactor);
        float steerAngle = steerInput * steerLimit;
        if (frontLeft != null) frontLeft.steerAngle = steerAngle;
        if (frontRight != null) frontRight.steerAngle = steerAngle;

        // Rear-wheel drive baseline. WheelCollider evaluates tire slip and surface friction.
        float drivenTorquePerWheel = throttleInput * engineTorqueNm * Mathf.Lerp(3.2f, 0.9f, speedFactor) * 0.5f;
        if (rearLeft != null) rearLeft.motorTorque = drivenTorquePerWheel;
        if (rearRight != null) rearRight.motorTorque = drivenTorquePerWheel;

        float brakeTorque = brakeInput * serviceBrakeTorqueNm;
        SetBrake(frontLeft, brakeTorque);
        SetBrake(frontRight, brakeTorque);
        SetBrake(rearLeft, Mathf.Max(brakeTorque, Input.GetKey(KeyCode.Space) ? handbrakeTorqueNm : 0f));
        SetBrake(rearRight, Mathf.Max(brakeTorque, Input.GetKey(KeyCode.Space) ? handbrakeTorqueNm : 0f));
    }

    private static void SetBrake(WheelCollider wheel, float torque)
    {
        if (wheel != null) wheel.brakeTorque = torque;
    }

    private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
    {
        if (wheel == null || visual == null) return;
        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        visual.SetPositionAndRotation(position, rotation);
    }

    private void ResetUpright()
    {
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
        transform.SetPositionAndRotation(transform.position + Vector3.up * 1.2f, Quaternion.LookRotation(forward, Vector3.up));
    }
}

