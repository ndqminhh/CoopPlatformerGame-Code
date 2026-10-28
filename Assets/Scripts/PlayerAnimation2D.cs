
using UnityEngine;

[RequireComponent(
    typeof(Animator),
    typeof(SpriteRenderer),
    typeof(Rigidbody2D)
)]
public class PlayerAnimation2D : MonoBehaviour
{
    [Header("Ground Detection")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.12f;

    [Header("Animation Settings")]
    public float runThreshold = 0.1f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private string currentAnimation = "";

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (groundCheck == null)
        {
            return;
        }

        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;

        float horizontalSpeed = rb.linearVelocity.x;

        string nextAnimation;

        if (!isGrounded)
        {
            nextAnimation = "Jump";
        }
        else if (Mathf.Abs(horizontalSpeed) > runThreshold)
        {
            nextAnimation = "Run";
        }
        else
        {
            nextAnimation = "Idle";
        }

        if (currentAnimation != nextAnimation)
        {
            animator.Play("Base Layer." + nextAnimation, 0, 0f);

            currentAnimation = nextAnimation;
        }

        if (horizontalSpeed > runThreshold)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalSpeed < -runThreshold)
        {
            spriteRenderer.flipX = true;
        }
    }
}
