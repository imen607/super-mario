using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private CapsuleCollider2D col;

    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Jump")]
    public float jumpForce = 10f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    private float inputAxis;
    private Vector2 velocity;

    // States (accessibles pour d'autres scripts comme PlayerSpriteRenderer)
    public bool grounded { get; private set; }
    public bool jumping { get; private set; }
    public bool running => Mathf.Abs(velocity.x) > 0.25f || Mathf.Abs(inputAxis) > 0.25f;
    public bool sliding => (inputAxis > 0f && velocity.x < 0f) || (inputAxis < 0f && velocity.x > 0f);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        inputAxis = Input.GetAxisRaw("Horizontal");

        // Flip sprite
        if (inputAxis != 0f)
        {
            transform.localScale = new Vector3(Mathf.Sign(inputAxis), 1f, 1f);
        }

        // Ground check with Raycast
        Vector2 rayOrigin = new Vector2(col.bounds.center.x, col.bounds.min.y);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, groundCheckDistance, groundLayer);
        grounded = hit.collider != null;

        // Jumping state
        jumping = Input.GetKeyDown(KeyCode.Space);

        // Jump
        if (jumping)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        // Apply horizontal movement in FixedUpdate for physics consistency
        velocity = rb.linearVelocity;
        rb.linearVelocity = new Vector2(inputAxis * moveSpeed, velocity.y);
    }

    private void OnDrawGizmosSelected()
    {
        if (col == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(
            new Vector2(col.bounds.center.x, col.bounds.min.y),
            new Vector2(col.bounds.center.x, col.bounds.min.y - groundCheckDistance)
        );
    }
}

