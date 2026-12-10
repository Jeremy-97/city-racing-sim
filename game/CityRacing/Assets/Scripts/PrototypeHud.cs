using UnityEngine;

public sealed class PrototypeHud : MonoBehaviour
{
    [SerializeField] private NorthHarborVehicleController vehicle;
    [SerializeField] private LapTimingGate timingGate;

    public void SetReferences(NorthHarborVehicleController car, LapTimingGate timer)
    {
        vehicle = car;
        timingGate = timer;
    }

    private void OnGUI()
    {
        if (vehicle == null) return;
        GUI.color = Color.white;
        GUI.Label(new Rect(24f, 20f, 240f, 40f), $"{vehicle.SpeedKph:000} km/h");
        GUI.Label(new Rect(24f, 50f, 360f, 30f), "WASD / 方向鍵：駕駛　Space：手煞車　R：重置");
        if (timingGate == null)
        {
            GUI.Label(new Rect(24f, 78f, 320f, 28f), "灰盒原型　|　北港環道");
            return;
        }
        GUI.Label(new Rect(24f, 78f, 360f, 28f), $"Lap {timingGate.CompletedLaps + 1}　Current {Format(timingGate.CurrentLapSeconds)}");
        GUI.Label(new Rect(24f, 106f, 360f, 28f), $"Last {Format(timingGate.LastLapSeconds)}　Best {Format(timingGate.BestLapSeconds)}");
    }

    private static string Format(float seconds) => seconds <= 0f ? "--:--.---" : System.TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss\.fff");
}
