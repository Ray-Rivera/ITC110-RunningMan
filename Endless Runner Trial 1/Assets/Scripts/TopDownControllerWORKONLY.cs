
using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownControllerWORKONLY : MonoBehaviour
{
    [SerializeField] private ScoreCounter scoreCounterReference;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform GFX;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform feetpos;
    [SerializeField] private float groundDistance = 0.25f;
    [SerializeField] private float jumpTime = 0.3f;
    [SerializeField] private float runSpeed = 5f;

    public float timeAlive;
    public float acceleration = .05f;

    // Jump sound
    public AudioClip jumpSound;

    [SerializeField] private float crouchHeight = 0.5f;

    private bool isGrounded = false;
    private bool isJumping = false;
    private float jumpTimer;

    void Start()
    {
        timeAlive = 1f;
    }

    void Update()
    {
        timeAlive += Time.deltaTime;

        if (runSpeed < 25 && timeAlive > 11)
        {
            runSpeed += acceleration * Time.deltaTime;
            runSpeed = Mathf.Min(runSpeed, 25);
        }

        isGrounded = Physics2D.OverlapCircle(
            feetpos.position, groundDistance, groundLayer);

        // Jump
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            isJumping = true;
            rb.linearVelocity = Vector2.up * jumpForce;

            // Play jump sound once
            if (jumpSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    jumpSound, transform.position);
            }
        }

        if (isJumping && Input.GetButton("Jump"))
        {
            if (jumpTimer < jumpTime)
            {
                rb.linearVelocity = Vector2.up * jumpForce;
                jumpTimer += Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        if (Input.GetButtonUp("Jump"))
        {
            isJumping = false;
            jumpTimer = 0;
        }

        // Crouch
        if (isGrounded && Input.GetButton("Crouch"))
        {
            GFX.localScale = new Vector3(
                GFX.localScale.x,
                crouchHeight,
                GFX.localScale.z);

            if (isJumping)
            {
                GFX.localScale = new Vector3(
                    GFX.localScale.x,
                    1f,
                    GFX.localScale.z);
            }
        }

        if (Input.GetButtonUp("Crouch"))
        {
            GFX.localScale = new Vector3(
                GFX.localScale.x,
                1f,
                GFX.localScale.z);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            runSpeed, rb.linearVelocityY);
    }
}
