using UnityEngine;

public class ZoomOnPinch : MonoBehaviour
{
    public float speed = 10f;
    public float closest = 3f, farthest = 15f;

    public void ZoomFrom(float pinchAmount)
    {
        float z = Mathf.Clamp(transform.localPosition.z - pinchAmount * speed, -farthest, -closest);
        transform.localPosition = new Vector3(0, 0, z);
    }
}
