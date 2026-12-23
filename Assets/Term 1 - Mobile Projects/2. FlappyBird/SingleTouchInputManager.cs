using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class SingleTouchInputManager : MonoBehaviour
{
    public InputActionAsset inputActionMap;
    public UnityEvent onTap;
    private InputAction actionPress;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        actionPress = inputActionMap["Press"];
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
        if (context.performed)
            onTap.Invoke();
    }

}
