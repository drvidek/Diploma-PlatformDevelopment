using UnityEngine;
using UnityEngine.InputSystem;

// This script reads input events from an InputActionAsset and updates public properties accordingly
// Another script would read the public properties from this component to determine player movement and actions
public class InputFromEvents : InputForPlayer
{
    public InputActionAsset inputActions;

    private InputAction actionMove, actionJump, actionSprint;

    #region  Write the behavior for input events first then come back to this section
    void Awake()
    {
        var playerActionMap = inputActions.FindActionMap("Player");
        actionMove = playerActionMap.FindAction("Move");
        actionJump = playerActionMap.FindAction("Jump");
        actionSprint = playerActionMap.FindAction("Sprint");
    }

    void OnEnable()
    {
        inputActions.Enable();

        actionMove.performed += SetDirection;
        actionJump.performed += SetJump;
        actionSprint.performed += SetSprint;
    }

    void OnDisable()
    {
        inputActions.Disable();

        actionMove.performed -= SetDirection;
        actionJump.performed -= SetJump;
        actionSprint.performed -= SetSprint;
    }
    #endregion

    // Input Action events provide a data bundle called 'CallbackContext'
    // It is the context of the input event, such as if it was performed or cancelled
    // It can also hold a value which we can 'read' for a variety of input types, such as Vector2 for movement
    private void SetDirection(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
    }
    
    private void SetJump(InputAction.CallbackContext context)
    {
        // .performed means the button was just pressed
        jumpPressed = context.performed;
        // .canceled means the button is no longer pressed
        // We combine performed and not canceled to determine if the button is currently held
        jumpHeld = context.performed || !context.canceled;
    }

    private void SetSprint(InputAction.CallbackContext context)
    {
        sprintHeld = context.performed || !context.canceled;
    }
}
