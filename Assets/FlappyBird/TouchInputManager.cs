using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TouchInputManager : MonoBehaviour
{
    public InputActionAsset inputActionMap;

    public UnityEvent<Vector2> onTouch;

    private InputAction actionPress;
    private InputAction actionPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        actionPress = inputActionMap["Press"];
        actionPosition = inputActionMap["Position"];
    }

    void OnEnable()
    {
        inputActionMap.Enable();
        actionPress.performed += TouchPerformed;
    }

    void OnDisable()
    {
        inputActionMap.Disable();
        actionPress.performed -= TouchPerformed;
    }

    public void TouchPerformed(InputAction.CallbackContext context)
    {
        onTouch.Invoke(actionPosition.ReadValue<Vector2>());
    }
}
