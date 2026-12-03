using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("MOVEMENT")]
    [SerializeField] private float MovementSpeed = 2f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public Animator anim;
    private Vector2 MovementDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(Vector2 Direction)
    {
        MovementDirection = Direction.normalized;
        if (MovementDirection.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (MovementDirection.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        if (MovementDirection.x == 0 && MovementDirection.y == 0)
        {
            anim.SetBool("Idle", true);
            anim.SetBool("Running", false);
        }
        else
        {
            anim.SetBool("Idle", false);
            anim.SetBool("Running", true);
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + MovementDirection * MovementSpeed * Time.fixedDeltaTime);
    }
}