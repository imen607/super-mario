using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EntityMovement : MonoBehaviour
{
    public float speed = 1f;
    public float directionChangeInterval = 2f;

    private Rigidbody2D rb;
    private Vector2 velocity;

    [SerializeField]
    private Vector2 direction = Vector2.left;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(ChangeDirectionRoutine());
    }

    private void OnEnable()
    {
        rb.WakeUp();
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
        rb.Sleep();
    }

    private void FixedUpdate()

    {

        velocity.x = direction.x * speed;
        velocity.y += Physics2D.gravity.y * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);

        // Réinitialiser la vitesse verticale si on touche le sol
        if (Physics2D.Raycast(rb.position, Vector2.down, 0.1f))
        {
            velocity.y = Mathf.Max(velocity.y, 0f);
        }

        // Tourner le sprite selon la direction
        if (direction.x > 0f)
            transform.localEulerAngles = new Vector3(0f, 180f, 0f);
        else if (direction.x < 0f)
            transform.localEulerAngles = Vector3.zero;
    }

    private IEnumerator ChangeDirectionRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(directionChangeInterval);
            direction = -direction;
        }
    }

    // Propriété publique pour d'autres scripts (Gommba, Koopa, etc.)
    public Vector2 Direction
    {
        get => direction;
        set => direction = value;
    }
}
