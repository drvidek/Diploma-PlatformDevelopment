using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Breakout
{
    public class SingleTouchInputManager : MonoBehaviour
    {
        public InputActionAsset inputActionMap;

        public UnityEvent onTap;

        public UnityEvent<Vector2> onTouch; // NEW

        private InputAction actionPress;
        private InputAction actionPosition; // NEW

        private bool isHeld;    // NEW

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            actionPress = inputActionMap["Press"];
            actionPosition = inputActionMap["Position"]; // NEW
        }

        void OnEnable()
        {
            inputActionMap.Enable();
            actionPress.performed += TouchPerformed;
            actionPress.canceled += TouchCancelled; // NEW
        }

        void OnDisable()
        {
            inputActionMap.Disable();
            actionPress.performed -= TouchPerformed;
            actionPress.canceled -= TouchCancelled; // NEW
        }

        public void TouchPerformed(InputAction.CallbackContext context)
        {
            isHeld = context.performed; // NEW
            if (context.performed)
                onTap.Invoke();
        }
        
        // NEW BELOW

        public void TouchCancelled(InputAction.CallbackContext context)
        {
            isHeld = false;
        }

        void Update()
        {
            if (isHeld)
            {
                onTouch.Invoke(actionPosition.ReadValue<Vector2>());
            }
        }
    }
}