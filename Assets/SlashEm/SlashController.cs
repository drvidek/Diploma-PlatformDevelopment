using System.Collections.Generic;
using UnityEngine;
using Interaction = ScreenInteractionController.ScreenInteraction;

public class SlashController : MonoBehaviour
{
    public Slash prefab;

    public Slash.Data slashData;

    private List<Slash> slashes = new();

    public static Camera mainCamera { get; private set; }

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void FixedUpdate()
    {
        // Iterate through all active slashes and attempt to cast them
        foreach (var slash in slashes)
        {
            slash.TryCast();
        }
    }

    public void ReadInteraction(Interaction screenInteraction)
    {
        foreach (var slash in slashes)
        {
            // If the current slash matches the screen interaction...
            if (slash.MatchInteraction(screenInteraction))
            {
                // Update the slash with the new interaction data
                slash.UpdateFromInteraction(screenInteraction);

                // We found a matching slash, so we can stop here
                return;
            }
        }

        // If no matching slash was found, add a new one
        AddNewSlash(screenInteraction);
    }

    private void AddNewSlash(Interaction screenInteraction)
    {
        // Get a new instance of the slash prefab
        var slash = Instantiate(prefab);

        // Initialise it with the relevant data
        slash.Initialise(screenInteraction, slashData);

        // Add it to the list of active slashes
        slashes.Add(slash);
        
        // Add a listener to the slash's onDestroy event to remove the slash from the active list
        slash.onDestroy += () => slashes.Remove(slash);
    }
}
