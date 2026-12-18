using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

// This script is designed to simplify reading an interaction with the screen
// It supports EnhancedTouch, reading from an Input Action Map, and getting inputs from the legacy Input system
public class ScreenInteractionController : MonoBehaviour
{
    /// <summary>
    /// Represents a single interaction with the screen, including its position, press state, and unique identifier.
    /// If the interaction is not pressed, the input has ended and is in its final frame.
    /// IDs will persist between frames for the duration of each individual touch.
    /// </summary>
    public struct ScreenInteraction
    {
        ////// TEACHER! Do not write every constructor at once
        /// Write the properties and the GetWorldPosition method first
        /// Start with the constructor for EnhancedTouch.Touch first, and write the matching code in Update.
        /// Then come back, write the next constructor for Input Action, go write the matching code, etc.
        /// Write the GetLegacyInteractions() method before writing the Legacy Input code in Update

        /// <summary>
        /// Initializes a new instance of the ScreenInteraction struct using an EnhancedTouch.Touch.
        /// </summary>
        /// <param name="touch"></param>
        public ScreenInteraction(Touch touch)
        {
            screenPosition = touch.screenPosition;
            isPressed = touch.inProgress;
            id = touch.touchId;
        }

        /// <summary>
        /// Initializes a new instance of the ScreenInteraction struct using the specified screen position, press state, and ID.
        /// </summary>
        /// <param name="screenPosition"></param>
        /// <param name="isPressed"></param>
        /// <param name="id"></param>
        public ScreenInteraction(Vector2 screenPosition, bool isPressed, int id)
        {
            this.screenPosition = screenPosition;
            this.isPressed = isPressed;
            this.id = id;
        }

        /// <summary>
        /// Initializes a new instance of the ScreenInteraction struct using a UnityEngine.Touch.
        /// </summary>
        /// <param name="touch"></param>
        public ScreenInteraction(UnityEngine.Touch touch)
        {
            screenPosition = touch.position;
            isPressed = touch.phase != UnityEngine.TouchPhase.Ended && touch.phase != UnityEngine.TouchPhase.Canceled;
            id = touch.fingerId;
        }

        // We'll use readonly here to make this struct immutable (unchangeable after construction)
        public readonly int id;
        public readonly Vector2 screenPosition;
        public readonly bool isPressed;

        // This helper method converts the struct's screen position to a world position using the specified camera.
        // You can optionally pass true to enable using the Z coordinate from the camera, otherwise it will default to a z of 0.
        public Vector3 GetWorldPosition(Camera camera, bool useZ = false)
        {
            var worldPosition = camera.ScreenToWorldPoint(screenPosition);
            if (!useZ)
            {
                worldPosition.z = 0f;
            }
            return worldPosition;
        }
    }

    [Tooltip("An optional Input Action Asset containing the actions for screen interaction. Should contain 'Press' and 'Position' actions. Ignored if not assigned.")]
    public InputActionAsset inputActions;

    [Range(1, 10)]
    public int touchesAllowed = 1;

    /// <summary>
    /// Signals a new interaction every frame during which contact is made with the screen.
    /// </summary>
    public UnityEvent<ScreenInteraction> onInteraction;

    public UnityEvent<int> onTouchCount;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        if (inputActions)
            inputActions.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        if (inputActions)
            inputActions.Disable();
    }

    void Update()
    {
        #region Multi-Touch Input handling
        // Check if there are touches from the Enhanced Touch system
        if (Touch.activeTouches.Count > 0)
        {
            int i = 0;
            foreach (var touch in Touch.activeTouches)
            {
                // Use each touch as the basis for a ScreenInteraction
                onInteraction.Invoke(new ScreenInteraction(touch));

                // Increment the touch counter and break if we've reached the allowed limit
                if (++i >= touchesAllowed)
                {
                    break;
                }
            }

            // Invoke the touch count event with the number of active touches
            onTouchCount.Invoke(i);

            // If there are active touches, we don't want to check other inputs
            return;
        }
        #endregion

        #region Input Action handling
        // If we have an input action asset assigned...
        if (inputActions != null)
        {
            // Check for input from the Input Action system (simulated touch)
            var action = inputActions["Press"];

            // We check for released so we know when a simulated touch ends
            if (action.IsPressed() || action.WasReleasedThisFrame())
            {
                // Manually construct a ScreenInteraction from the input actions
                onInteraction.Invoke(new ScreenInteraction(inputActions["Position"].ReadValue<Vector2>(), action.IsPressed(), 0));

                // Since we're simulating a single touch, we invoke the touch count with 1
                onTouchCount.Invoke(1);

                // Like before, we should return here early to avoid processing other input methods
                return;
            }
        }
        #endregion

        #region Legacy Input handling (Editor only)
        // We don't want to use the old input manager at all,
        // unless we're in the Unity Editor for testing purposes
        // So we will conditional compile the following code to only run in the Unity Editor

#if UNITY_EDITOR
        // Get legacy interactions 
        var legacyInteractions = GetLegacyInteractions();
        // Invoke an event for each legacy interaction
        foreach (var interaction in legacyInteractions)
        {
            onInteraction.Invoke(interaction);
        }

        // Invoke the touch count event with the number of legacy interactions
        onTouchCount.Invoke(legacyInteractions.Length);
#endif

        #endregion
    }

    /// <summary>
    /// Retrieves any current legacy touch our mouse inputs and constructs corresponding ScreenInteraction objects.
    /// </summary>
    public static ScreenInteraction[] GetLegacyInteractions()
    {
        // If there are any active touches...
        if (Input.touchCount > 0)
        {
            ScreenInteraction[] interactions = new ScreenInteraction[Input.touchCount];
            // Loop through all touches allowed and construct ScreenInteraction objects for each one
            for (int i = 0; i < Input.touchCount; i++)
            {
                UnityEngine.Touch touch = Input.GetTouch(i);
                interactions[i] = new ScreenInteraction(touch);
            }

            // Since touches count as mouse inputs, we need to stop early here or we will get duplicate input events
            return interactions;
        }

        // If there's no touches, we fall back to checking the mouse input

        // If the mouse is held down or released, we consider it as an interaction
        if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
        {
            // 'isPressed' here is based on whether the mouse button is held down, so we can capture the interaction ending
            var interaction = new ScreenInteraction(Input.mousePosition, Input.GetMouseButton(0), 0);
            return new ScreenInteraction[] { interaction };
        }

        // Returning an empty array is safer than returning null
        // You can 'iterate' over an empty array, but a null value will throw an error
        return new ScreenInteraction[0];
    }
}