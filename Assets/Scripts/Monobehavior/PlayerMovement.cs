
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("PLAYER MOVEMENT")]

    [SerializeField] private float HorizontalSpeed = 4;
    [SerializeField] private float VerticalSpeed = 2;

    private float HorizontalInput;
    private float VerticalInput;
    [SerializeField] GameObject Signs;
    public bool isStunned = false;
    public Animator anim;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (!isStunned)
        {
            HorizontalInput = Input.GetAxisRaw("Horizontal");
            VerticalInput = Input.GetAxisRaw("Vertical");
            if (HorizontalInput < 0)
            {
                spriteRenderer.flipX = true;
            }
            else if (HorizontalInput > 0)
            {
                spriteRenderer.flipX = false;
            }
        }
        else
        {
            HorizontalInput = 0;
            VerticalInput = 0;
        }
        if (HorizontalInput == 0 && VerticalInput == 0)
        {
            anim.SetBool("Idle", true);
            anim.SetBool("Running", false);
        }
        else
        {
            anim.SetBool("Idle", false);
            anim.SetBool("Running", true);
        }
        if (transform.position.y > -2.7)
        {
            Signs.SetActive(true);
        }
        else
        {
            Signs.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        Vector2 Movement = new Vector2(HorizontalInput * HorizontalSpeed, VerticalInput * VerticalSpeed);
        rb.MovePosition(rb.position + Movement * Time.fixedDeltaTime);
    }
}
