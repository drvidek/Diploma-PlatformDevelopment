using System.Linq;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    ////// TEACHER! Do not implement the singleton at first
    /// The learners have not yet covered properties, so this will overwhelm them
    /// Write the rest of this script first
    #region Exclude this singleton implementation at first
    // Singleton - a design pattern to help simplify accessing objects
    // A singleton is a static instance of a class
    // It acts as a central source of information and functionality
    private static RoundManager _singleton;

    // It is publicly accessible via a property for other scripts to reference and read
    // It should be the ONLY instance of the class in your scene/in memory
    public static RoundManager Singleton
    {
        get
        {
            return _singleton;
        }
        private set
        {
            // If a singleton is already set
            if (_singleton != null)
            {
                // Display a warning
                Debug.LogWarning("RoundManager already has a singleton! Make sure there is only one RoundManager in your scene.");

                // Destroy the imposter component
                Destroy(value);

                // Stop here
                return;
            }

            // Otherwise we can set this component as the singleton
            _singleton = value;
        }
    }


    public void Awake()
    {
        Singleton = this;
    }

    private void OnDestroy()
    {
        if (Singleton == this)
            _singleton = null;
    }
    #endregion

    // This is a special field called a property
    // We can separately control how scripts read and write this value
    // Here, the value is public, so 'get' indicates public reading
    // The 'private set' indicates only this class can modify the value
    public bool roundActive { get; private set; } = true;

    private IStop[] stoppers;

    private IRestart[] restarters;


    public void Start()
    {
        Application.targetFrameRate = 60;

        stoppers = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<IStop>().ToArray();
        restarters = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<IRestart>().ToArray();
    }

    public void NewGame()
    {
        roundActive = true;

        foreach (IRestart item in restarters)
        {
            item.Restart();
        }
    }

    public void EndGame()
    {
        roundActive = false;
        foreach (IStop item in stoppers)
        {
            item.Stop();
        }
    }
}
