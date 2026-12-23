using UnityEngine;

public class CameraFlyover : MonoBehaviour
{
    public float speedHorizontal = 10f; // Speed at which the camera moves
    public float speedVertical = 5f; // Speed at which the camera moves vertically
    public float rotationSensitivity = 1f;
    public Vector2 movementDirection { get; set; } = Vector2.zero;
    public Vector2 rotation { get; set; } = Vector2.zero; // Rotation of the camera based on mouse input

    public bool ascending { get; set; } = false;
    public bool descending { get; set; } = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rotation = new Vector2(transform.eulerAngles.x, transform.eulerAngles.y);
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate the camera based on mouse input
        Vector3 rotationCurrent = transform.eulerAngles;
        // Convert the rotation angle to the range [-180, 180] to handle clamping correctly
        if (rotationCurrent.x > 180f)
            rotationCurrent.x -= 360f;
        // Apply the rotation based on mouse input
        rotationCurrent.x -= rotation.y * rotationSensitivity;
        rotationCurrent.y += rotation.x * rotationSensitivity;
        rotationCurrent.x = Mathf.Clamp(rotationCurrent.x, -80f, 80f);
        transform.eulerAngles = rotationCurrent;

        // Calculate the movement vector based on the input direction and transform it to world space
        Vector3 movement = new Vector3(movementDirection.x, 0f, movementDirection.y);
        movement = transform.TransformDirection(movement);
        // Determine the vertical movement direction based on ascending and descending flags
        int ySign = ascending && descending ? 0 :
                    ascending ? 1 :
                    descending ? -1 :
                    0;
        // Move the camera based on the movement direction
        transform.position += speedHorizontal * Time.deltaTime * movement + ySign * speedVertical * Time.deltaTime * Vector3.up;
    }
}
