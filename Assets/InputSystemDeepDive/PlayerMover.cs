using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private InputForPlayer input;
    private CharacterController controller;

    float ySpeed;

    void Awake()
    {
        input = GetComponent<InputForPlayer>();
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        // By offloading our input checking to the InputForPlayer component,
        // we can keep our movement logic clean and focused on movement calculations

        Vector2 direction = input.direction;
        Vector3 movement = new Vector3(direction.x, 0f, direction.y);

        movement *= input.sprintHeld ? sprintSpeed : moveSpeed;

        ySpeed += gravity * Time.deltaTime;

        if (controller.isGrounded)
        {
            ySpeed = -1f;
            if (input.jumpPressed)
            {
                ySpeed = jumpPower;
            }
        }

        movement.y = ySpeed;

        controller.Move(movement * Time.deltaTime);
    }
}
