using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Interaction = ScreenInteractionController.ScreenInteraction;

public class InteractionToDrag : MonoBehaviour
{
    [Tooltip("Maximum allowed drag distance per frame, to prevent misinterpreting frame-perfect taps as one continuous drag")]
    [SerializeField] private float dragMaximum = 100f;
    public UnityEvent<Vector2> onDrag;

    // Previous touch position for calculating drag delta
    private Vector2 previousTouchPosition;

    private int previousId = -1;

    private List<Interaction> interactions = new List<Interaction>();

    public void QueueInteraction(Interaction screenInteraction)
    {
        interactions.Add(screenInteraction);
    }

    public void LateUpdate()
    {
        // Only process rotation if there is exactly one interaction
        if (interactions.Count == 1)
        {
            UpdateFromInteraction(interactions[0]);
        }
        interactions.Clear();
    }

    private void UpdateFromInteraction(Interaction screenInteraction)
    {
        // If the interaction is ending, reset the previous touch position and return.
        if (!screenInteraction.isPressed)
        {
            EndDrag();
            return;
        }

        // If we're swapping fingers, update the previousId and previousTouchPosition and nothing else.
        if (screenInteraction.id != previousId)
        {
            StartDrag(screenInteraction);
            return;
        }

        // If we make it this far, we should be able to calculate the touch delta and rotate the object accordingly.
        PerformDrag(screenInteraction);
    }

    void StartDrag(Interaction screenInteraction)
    {
        previousId = screenInteraction.id;
        previousTouchPosition = screenInteraction.screenPosition;
    }

    void PerformDrag(Interaction screenInteraction)
    {
        if (previousTouchPosition != Vector2.zero)
        {
            Vector2 touchDelta = screenInteraction.screenPosition - previousTouchPosition;

            // Square root is expensive so we'll compare square magnitude instead
            if (touchDelta.sqrMagnitude <= dragMaximum * dragMaximum)
            {
                onDrag?.Invoke(touchDelta);
            }
        }

        previousTouchPosition = screenInteraction.screenPosition;
    }

    void EndDrag()
    {
        previousTouchPosition = Vector2.zero;
        previousId = -1;
    }
}
