using UnityEngine;

public class DragToRotate : MonoBehaviour
{
    public float speed = 1f;

    public float verticalMin = -45f, verticalMax = 70f;
    
    private float currentVerticalAngle = 0f;

    void Start()
    {
        currentVerticalAngle = transform.localEulerAngles.x;
    }

    public void Rotate(Vector2 touchDelta)
    {
        float rotationX = touchDelta.x * speed;
        float rotationY = -touchDelta.y * speed;

        currentVerticalAngle = Mathf.Clamp(currentVerticalAngle + rotationY, verticalMin, verticalMax);
        transform.localEulerAngles = new Vector3(currentVerticalAngle, transform.localEulerAngles.y + rotationX, 0);
    }
}
