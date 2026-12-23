using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class InputReader : MonoBehaviour
{
    public UnityEvent<Vector2> onMove;
    public UnityEvent<Vector2> onLook;
    public UnityEvent<bool> onJump;
    public UnityEvent<bool> onCrouch;

    public void OnJump(InputValue value)
    {
        onJump.Invoke(value.isPressed);
    }

    public void OnCrouch(InputValue value)
    {
        onCrouch.Invoke(value.isPressed);
    }

    public void OnMove(InputValue value)
    {
        onMove.Invoke(value.Get<Vector2>());
    }

    public void OnLook(InputValue value)
    {
        onLook.Invoke(value.Get<Vector2>());
    }
}
