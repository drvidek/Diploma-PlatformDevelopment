using UnityEngine;

public class PipePair : MonoBehaviour
{
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Go()
    {
        rb.linearVelocity = Vector2.left * speed;
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }
}
