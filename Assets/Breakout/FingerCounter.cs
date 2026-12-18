using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.EnhancedTouch;
// Define 'Touch' in this script as referring to 'UnityEngine.InputSystem.EnhancedTouch.Touch', not the default 'UnityEngine.Touch'
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class FingerCounter : MonoBehaviour
{
    public UnityEvent<int> onFingerCount;

    void OnEnable()
    {
        // We must manually enable EnhancedTouchSupport to read touch inputs
        EnhancedTouchSupport.Enable();
    }
    
    void OnDisable()
    {
        // We should disable EnhancedTouchSupport when this component is disabled to clean up
        EnhancedTouchSupport.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        // We can read from the Touch struct to determine what touches we have currently
        int fingerCount = Touch.activeTouches.Count;
        onFingerCount.Invoke(fingerCount);
    }
}
