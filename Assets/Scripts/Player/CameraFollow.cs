using UnityEngine;

public sealed class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5.2f, -6.5f);
    public Vector3 lookOffset = new Vector3(0f, 1.3f, 2.2f);
    [Min(0f)] public float smoothSpeed = 10f;

    private void LateUpdate()
    {
        if (!target) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset,
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
        transform.LookAt(target.position + lookOffset);
    }
}
