using UnityEngine;
using UnityEngine.Events;

public class Ball : MonoBehaviour, IRestart, IStop
{
    [SerializeField] private float speed = 3;
    public UnityEvent<int> onScore;
    private Rigidbody2D rb;

    #region Exclude until second pass
    private Transform follow;

    private bool caught = false;

    private bool catchable = false;
    #endregion

    #region Exclude until third pass
    public const float maximumAngle = 90f;

    [Range(0, maximumAngle)] public float minimumAngle;

    #endregion

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Restart();
    }

    public void Update()
    {
        #region Exclude until second pass
        if (caught)
        {
            transform.position = new Vector3(follow.position.x, transform.position.y, 0);

            if (!catchable)
            {
                caught = false;
                rb.linearVelocity = Vector2.down * speed;
            }

            return;
        }
        #endregion

        #region Exclude until third pass
        ApplyVelocityCorrection();
        #endregion
    }

    #region Exclude until third pass    
    private void ApplyVelocityCorrection()
    {
        var direction = rb.linearVelocity.normalized;

        // Get the target vertical direction, preferring upwards if there isn't one
        Vector3 pureDirection = new Vector3(0, direction.y == 0 ? 1 : Mathf.Sign(direction.y), 0);

        // If the dot product is less than our desired angle...
        if (Vector3.Dot(pureDirection, direction) * maximumAngle < minimumAngle)
        {
            // Get the raw angle between our current direction and the pure direction
            float signedAngle = Vector3.SignedAngle(pureDirection, direction, Vector3.forward);

            // Get the sign of that angle
            float angleDirection = Mathf.Sign(signedAngle);

            // Get the degrees allowed
            float angleRotation = (maximumAngle - minimumAngle) * angleDirection;

            // Rotate the pure direction using the desired angle
            Vector3 finalDirection = Quaternion.AngleAxis(angleRotation, Vector3.forward) * pureDirection;

            // That informs our final velocity
            rb.linearVelocity = finalDirection * speed;
        }

        if (rb.linearVelocity.magnitude != speed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }
    #endregion

    #region Exclude until second pass
    public void SetCatchable(bool value)
    {
        catchable = value;
    }
    #endregion

    private void OnCollisionEnter2D(Collision2D collision)
    {
        #region Exclude until second pass
        if (collision.transform.parent?.GetComponent<Paddle>())
        {
            if (catchable)
            {
                rb.linearVelocity = Vector2.zero;
                caught = true;
                follow = collision.transform;
            }
        }
        #endregion

        if (collision.gameObject.GetComponent<Brick>())
        {
            collision.gameObject.SetActive(false);
            onScore.Invoke(1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.tag == "Killzone")
        {
            RoundManager.Singleton.EndGame();
        }
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }

    public void Restart()
    {
        rb.simulated = true;
        transform.position = Vector3.zero;
        rb.linearVelocity = Random.insideUnitCircle.normalized * speed;
    }
}
