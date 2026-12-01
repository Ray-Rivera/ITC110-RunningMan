using UnityEngine;

public class TopDownControllerWORKONLY : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Sets horizontal velocity while keeping current vertical velocity (for jumping/falling)
        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
    }
}