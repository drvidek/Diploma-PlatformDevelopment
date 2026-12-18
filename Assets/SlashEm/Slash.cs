using UnityEngine;
using System;
using Interaction = ScreenInteractionController.ScreenInteraction;

public class Slash : MonoBehaviour
{
    [Serializable]
    public struct Data
    {
        public float minWorldDistance;

        public float worldRadius;

        public LayerMask hitMask;
    }

    public TrailRenderer trail;

    public Action onDestroy;

    public bool isActive { get; private set; }

    private int id;

    private Data data;

    // Used to calculate a valid slash distance
    private Vector3 previousPosition;

    public void Initialise(Interaction screenInteraction, Data data)
    {
        id = screenInteraction.id;
        this.data = data;
        UpdateFromInteraction(screenInteraction);
    }

    public void UpdateFromInteraction(Interaction screenInteraction)
    {
        // If the interaction is ending,
        if (!screenInteraction.isPressed)
        {
            // We allow the trail to destroy this slash when it's done rendering
            trail.autodestruct = true;
            return;
        }

        // Else we should move to a new position based on the slash
        transform.position = screenInteraction.GetWorldPosition(SlashController.mainCamera);
    }

    /// <summary>
    /// Try to cast the slash between its previous and current positions, hitting any enemies in between.
    /// </summary>
    public void TryCast()
    {
        // Get the total change in position since last FixedUpdate
        Vector3 delta = transform.position - previousPosition;

        // Cache a new previous position for next FixedUpdate
        previousPosition = transform.position;

        // .magnitude is expensive so it's worth calculating and caching
        float distanceTravelled = delta.magnitude;

        // Determine our active status based on how far we travelled since last FixedUpdate
        // Assign this to the trail's emitting status as well as the isActive flag
        trail.emitting = isActive = distanceTravelled >= data.minWorldDistance;

        // If we didn't travel far enough, stop here
        if (!isActive)
            return;

        // Perform a circle cast to detect any enemies within the slash's radius along its movement path
        foreach (var hit in Physics2D.CircleCastAll(transform.position, data.worldRadius, delta.normalized, distanceTravelled, data.hitMask))
        {
            // If we hit an enemy, call its Kill method
            hit.collider.GetComponent<Enemy>().Kill();
        }
    }

    // Used to match a screen interaction with a slash, based on the ID
    public bool MatchInteraction(Interaction interaction)
    {
        return id == interaction.id;
    }

    private void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
