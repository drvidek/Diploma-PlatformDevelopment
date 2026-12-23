using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InputForPlayer : MonoBehaviour
{
    /// <summary>
    /// The input direction from the player, e.g. arrow keys
    /// </summary>
    public Vector2 direction { get; protected set; }
    
    /// <summary>
    /// Whether jump was pressed this frame (resets every LateUpdate)
    /// </summary>
    public bool jumpPressed{ get; protected set; }

    /// <summary>
    /// Whether jump is currently held
    /// </summary>
    public bool jumpHeld { get; protected set; }

    /// <summary>
    /// Whether sprint is currently held
    /// </summary>
    public bool sprintHeld { get; protected set; }

    void LateUpdate()
    {
        // Assume at the end of a frame that jump is not pressed for the next frame
        jumpPressed = false;
    }
}
