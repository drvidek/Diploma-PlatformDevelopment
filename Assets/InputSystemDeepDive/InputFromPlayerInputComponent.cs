using UnityEngine;
using UnityEngine.InputSystem;

// This script reads input events from a PlayerInput component attached to the same GameObject
// It supports both BroadcastMessages and UnityEvent input handling
// This implementation is very friendly for multiplayer setups
// This approach does not need a reference to an InputActionAsset because that is handled by the PlayerInput component
public class InputFromPlayerInputComponent : InputForPlayer
{
    #region Send/Broadcast Messages
    // Methods must be named 'OnActionName', e.g. 'OnJump', 'OnSprint'
    // Methods may have an InputValue parameter, for more information than "this was pressed"
    // BroadcastMessages messages will fire when buttons are pressed ONLY, unless 'Press and Release' is enabled in the Input Action
    public void OnMove(InputValue inputValue)
    {
        // .Get<T>() gets the contained value from the input
        direction = inputValue.Get<Vector2>();
    }

    public void OnJump(InputValue inputValue)
    {
        // InputValue.isPressed will be true if the button has just been pressed
        // If you are using 'Press and Release', this will also fire when the button is released, and .isPressed will be false
        jumpPressed = inputValue.isPressed;
        jumpHeld = inputValue.isPressed;
    }

    public void OnSprint(InputValue inputValue)
    {
        sprintHeld = inputValue.isPressed;
    }
    #endregion

    #region UnityEvent
    // Methods can be named anything
    // Methods may have an InputAction.CallbackContext parameter for specifics about the action
    // UnityEvent messages will fire ANYTIME the input value changes, from press to release, without extra setup
    public void UpdateJumpValue(InputAction.CallbackContext callbackContext)
    {
        // CallbackContext contains different 'phases' we can check
        // .performed means the button was just pressed
        jumpPressed = callbackContext.performed;

        // .cancelled means the button is no longer pressed
        jumpHeld = callbackContext.performed || !callbackContext.canceled;
    }

    public void SetDirection(InputAction.CallbackContext callbackContext)
    {
        // .ReadValue<T>() gets the contained value from an input via a CallbackContext
        direction = callbackContext.ReadValue<Vector2>();
    }

    public void UpdateSprintValue(InputAction.CallbackContext callbackContext)
    {
        sprintHeld = callbackContext.performed || !callbackContext.canceled;
    }
    #endregion
}
