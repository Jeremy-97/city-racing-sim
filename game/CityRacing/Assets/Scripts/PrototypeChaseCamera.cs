using UnityEngine;

public sealed class PrototypeChaseCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 4.2f, -8.5f);
    [SerializeField, Min(0.1f)] private float followSharpness = 5f;

    public void SetTarget(Transform value) => target = value;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.TransformPoint(localOffset);
        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, blend);
        Quaternion look = Quaternion.LookRotation(target.position + target.forward * 5f - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, blend);
    }
}
