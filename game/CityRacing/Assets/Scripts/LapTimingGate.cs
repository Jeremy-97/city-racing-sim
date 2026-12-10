using UnityEngine;

public sealed class LapTimingGate : MonoBehaviour
{
    private float lapStartedAt;
    private float lastGateCrossingAt = -10f;
    private bool timing;
    private int completedLaps;

    public int CompletedLaps => completedLaps;
    public float BestLapSeconds { get; private set; }
    public float CurrentLapSeconds => timing ? Time.time - lapStartedAt : 0f;
    public float LastLapSeconds { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        NorthHarborVehicleController car = other.GetComponentInParent<NorthHarborVehicleController>();
        if (car == null || Time.time - lastGateCrossingAt < 3f) return;
        if (Vector3.Dot(car.GetComponent<Rigidbody>().linearVelocity, transform.right) <= 1f) return;

        lastGateCrossingAt = Time.time;
        if (!timing)
        {
            timing = true;
            lapStartedAt = Time.time;
            return;
        }

        LastLapSeconds = Time.time - lapStartedAt;
        completedLaps++;
        if (BestLapSeconds <= 0f || LastLapSeconds < BestLapSeconds)
            BestLapSeconds = LastLapSeconds;
        lapStartedAt = Time.time;
    }
}
