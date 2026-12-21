using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using ScreenInteraction = ScreenInteractionController.ScreenInteraction;

public class InteractionToPinch : MonoBehaviour
{
    /// <summary>
    /// Invoked when a pinch gesture is detected. The float parameter represents the pinch delta normalized 0..1 by the screen width.
    /// </summary>
    public UnityEvent<float> onPinch;
    private float previousDelta;
    private List<ScreenInteraction> interactions = new List<ScreenInteraction>();

    private float screenWidth;

    private bool isPinching;

    private void Awake()
    {
        // Use the smaller dimension of the screen to normalize pinch amount.
        screenWidth = Mathf.Min(Screen.width, Screen.height);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Only process pinch if there are exactly two interactions.
        if (interactions.Count == 2)
        {
            ProcessPinch();
        }
        else
        {
            // If there are not exactly two interactions, we are not pinching.
            EndPinch();
        }

        interactions.Clear();
    }

    public void QueueInteraction(ScreenInteraction screenInteraction)
    {
        interactions.Add(screenInteraction);
    }

    void ProcessPinch()
    {
        // Calculate the current distance between the two touch points.
        float delta = Vector2.Distance(interactions[0].screenPosition, interactions[1].screenPosition);

        // If we are already pinching, calculate the pinch amount and invoke the event.
        if (isPinching)
        {
            PerformPinch(delta);
        }

        // Set the previous delta for next time and mark that we are pinching.
        previousDelta = delta;
        isPinching = true;
    }

    void PerformPinch(float delta)
    {
        float pinchAmount = delta - previousDelta;
        onPinch.Invoke(pinchAmount / screenWidth);
    }

    void EndPinch()
    {
        isPinching = false;
    }
}
