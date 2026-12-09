using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public new BoxCollider2D collider;
    public Rigidbody2D rb;
    private float width;
    public float scrollSpeed = -6f;
    void Start()
    {
        collider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        width = collider.size.x * transform.localScale.x;
        collider.enabled = false;

        rb.linearVelocity = new Vector2(scrollSpeed, 0);

    }

    void Update()
    {
        if (transform.position.x < -width)
        {
            Vector2 resetPosition = new Vector2(width * 2f, 0);
            transform.position = (Vector2)transform.position + resetPosition;
        }
    }


}
