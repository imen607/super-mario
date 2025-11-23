using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AnimatedSprite))]
[RequireComponent(typeof(EntityMovement))]
public class Koopa : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Sprite shellSprite;
    [SerializeField] private float shellSpeed = 12f;
    [SerializeField] private LayerMask shellLayer;

    private bool isShelled;
    private bool isPushed;
    private Rigidbody2D rb;
    private AnimatedSprite animatedSprite;
    private EntityMovement movement;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animatedSprite = GetComponent<AnimatedSprite>();
        movement = GetComponent<EntityMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        shellLayer = LayerMask.NameToLayer("Shell");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isShelled) return;

        if (collision.gameObject.TryGetComponent(out Player player))
        {
            if (player.starpower)
            {
                Hit();
            }
            else if (IsHitFromAbove(collision))
            {
                EnterShell();
            }
            else
            {
                player.Hit();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isShelled && other.TryGetComponent(out Player player))
        {
            if (!isPushed)
            {
                Vector2 direction = new Vector2(
                    transform.position.x - other.transform.position.x,
                    0f
                ).normalized;
                PushShell(direction);
            }
            else if (!player.starpower)
            {
                player.Hit();
            }
        }
        else if (!isShelled && other.gameObject.layer == shellLayer)
        {
            Hit();
        }
    }

    private bool IsHitFromAbove(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Vector2.Dot(contact.normal, Vector2.up) > 0.5f)
                return true;
        }
        return false;
    }

    private void EnterShell()
    {
        isShelled = true;
        spriteRenderer.sprite = shellSprite;
        animatedSprite.enabled = false;
        movement.enabled = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void PushShell(Vector2 direction)
    {
        isPushed = true;
        rb.isKinematic = false;
        movement.Direction = direction;
        movement.speed = shellSpeed;
        movement.enabled = true;
        gameObject.layer = shellLayer;
    }

    private void Hit()
    {
        animatedSprite.enabled = false;
        if (TryGetComponent(out DeathAnimation deathAnimation))
            deathAnimation.enabled = true;
        Destroy(gameObject, 3f);
    }

    private void OnBecameInvisible()
    {
        if (isPushed) Destroy(gameObject);
    }

}