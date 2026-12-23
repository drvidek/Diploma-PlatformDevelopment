using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using Interaction = ScreenInteractionController.ScreenInteraction;

public class InteractionToTap : MonoBehaviour
{
    [SerializeField] private float tapMaximumDuration = 0.3f;
    [SerializeField] private float tapMaximumMovement = 15f;
    public UnityEvent<Vector2> onTap;

    private List<Interaction> interactions = new List<Interaction>();

    private float timeTapStart;

    private Vector2 positionTapStart;

    private int currentId = -1;

    public void QueueInteraction(Interaction screenInteraction)
    {
        interactions.Add(screenInteraction);
    }

    void LateUpdate()
    {
        // If there are no fingers on the screen, we can prepare to read a new tap next frame
        if (interactions.Count == 0)
        {
            currentId = -1;
            return;
        }

        // If there are too many fingers, cancel the tap
        if (interactions.Count > 1)
        {
            CancelTap();
            return;
        }

        // If the tap is valid...
        if (ValidateTap())
        {
            // If the interaction is released, the tap is ready to be performed
            if (!interactions[0].isPressed)
            {
                PerformTap();
            }
        }

        // Clear the interactions list for the next frame
        interactions.Clear();
    }

    void StartTap()
    {
        timeTapStart = Time.time;
        currentId = interactions[0].id;
        positionTapStart = interactions[0].screenPosition;
    }

    void CancelTap()
    {
        // We explicitly don't clear currentId here because we want to control when a new tap can start
        timeTapStart = 0f;
        positionTapStart = Vector2.zero;
        interactions.Clear();
    }

    void PerformTap()
    {
        onTap?.Invoke(interactions[0].screenPosition);
        CancelTap();
    }

    bool ValidateTap()
    {
        // If we haven't started a tap yet, start one with the current interaction
        if (currentId == -1)
        {
            StartTap();

            // It's not a valid tap yet because we just started it
            return false;
        }

        // If the interaction is correct, and we're within our duration, and we haven't moved too far, it's a valid tap
        if (interactions[0].id == currentId &&
            Time.time - timeTapStart <= tapMaximumDuration &&
            Vector2.Distance(positionTapStart, interactions[0].screenPosition) <= tapMaximumMovement)
        {
            return true;
        }

        // Else it's not valid and we should cancel the tap
        CancelTap();
        return false;
    }

}
