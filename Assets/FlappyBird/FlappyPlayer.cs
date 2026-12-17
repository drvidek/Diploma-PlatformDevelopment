using UnityEngine;
using UnityEngine.Events;

/////// TEACHER! Do not implement the interface at first
/// You will implement them later after we start writing the RoundManager
public class FlappyPlayer : MonoBehaviour, IRestart
{
    // How much force is applied when the player jumps
    [SerializeField] private float jumpPower = 3f;
    // Event invoked when the player scores
    public UnityEvent<int> onScore;
    // Reference to the rigidbody component of the player
    private Rigidbody2D rb;
    // The initial position of the player
    private Vector3 homePosition;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        homePosition = transform.position;
    }

    public void Jump()
    {
        #region Exclude this until after we write the Singleton code
        if (!RoundManager.Singleton.roundActive)
            return;
        #endregion

        rb.linearVelocity = Vector2.up * jumpPower;
    }

    #region Exclude this until after we create the Interfaces
    public void Restart()
    {
        rb.simulated = true;
        transform.position = homePosition;
    }
    #endregion

    #region Exclude this until after we write the Singleton code
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // We could make this 'IStop' behaviour
        // But since this event is the reason to stop, it's arguably clearer to put it here directly
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        // Trigger the end of the game through the RoundManager singleton
        RoundManager.Singleton.EndGame();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!RoundManager.Singleton.roundActive)
            return;
        
        // If the trigger is with a PipePair, invoke the score event
        if (collision.attachedRigidbody && collision.attachedRigidbody.GetComponent<PipePair>())
        {
            onScore.Invoke(1);
        }
    }
    #endregion
}
