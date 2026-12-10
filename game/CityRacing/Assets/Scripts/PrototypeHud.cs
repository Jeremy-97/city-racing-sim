using UnityEngine;

public sealed class PrototypeHud : MonoBehaviour
{
    [SerializeField] private NorthHarborVehicleController vehicle;

    public void SetVehicle(NorthHarborVehicleController value) => vehicle = value;

    private void OnGUI()
    {
        if (vehicle == null) return;
        GUI.color = Color.white;
        GUI.Label(new Rect(24f, 20f, 240f, 40f), $"{vehicle.SpeedKph:000} km/h");
        GUI.Label(new Rect(24f, 50f, 360f, 30f), "WASD / 方向鍵：駕駛　Space：手煞車　R：重置");
        GUI.Label(new Rect(24f, 78f, 320f, 28f), "灰盒原型　|　北港環道　|　圈速計時待加入");
    }
}
