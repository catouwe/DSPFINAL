using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 80f;
    [SerializeField] private float jumpPower;
    private float currentSpeed;

    [Header("Coyote Time")]
    [SerializeField] private float coyoteTime;
    private float coyoteCounter;

    [Header("Multiple Jumps")]
    [SerializeField] private int extraJumps;
    private int jumpCounter;

    [Header("Wall Jumping")]
    [SerializeField] private float wallJumpX;
    [SerializeField] private float wallJumpY;

    [Header("Layers")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    [Header("Sounds")]
    [SerializeField] private AudioClip jumpSound;

    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;
    private bool justJumped;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        coyoteCounter = coyoteTime;
        jumpCounter = extraJumps;
        currentSpeed = 0;
        wallJumpCooldown = 0;
        body.velocity = Vector2.zero;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        wallJumpCooldown -= Time.deltaTime;

        HandleFlip();
        HandleAnimations();
        HandleJumpInput();
        HandleMovement();
    }

    private void HandleFlip()
    {
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(5, 5, 5);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-5, 5, 5);
    }

    private void HandleAnimations()
    {
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", isGrounded());
    }

    private void HandleJumpInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            Jump();

        if (Input.GetKeyUp(KeyCode.Space) && body.velocity.y > 0)
            body.velocity = new Vector2(body.velocity.x, body.velocity.y / 2);
    }

    private void HandleMovement()
    {
        if (onWall() && wallJumpCooldown <= 0)
        {
            // Stick to wall
            body.gravityScale = 0;
            body.velocity = Vector2.zero;
            currentSpeed = 0;
        }
        else
        {
            body.gravityScale = 7;

            // Accelerate and decelerate
            currentSpeed = horizontalInput != 0
                ? Mathf.MoveTowards(currentSpeed, horizontalInput * maxSpeed, acceleration * Time.deltaTime)
                : Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.deltaTime);

            // Don't override Y velocity on the frame we jump
            if (justJumped)
                justJumped = false;
            else
                body.velocity = new Vector2(currentSpeed, body.velocity.y);

            if (isGrounded())
            {
                coyoteCounter = coyoteTime;
                jumpCounter = extraJumps;
            }
            else
                coyoteCounter -= Time.deltaTime;
        }
    }

    private void Jump()
    {
        if (coyoteCounter <= 0 && !onWall() && jumpCounter <= 0) return;

        justJumped = true;
        SoundManager.instance?.PlaySound(jumpSound); 

        if (onWall())
        {
            WallJump();
            return;
        }

        // Ground or coyote jump
        if (isGrounded() || coyoteCounter > 0)
        {
            body.velocity = new Vector2(body.velocity.x, jumpPower);
        }
        else if (jumpCounter > 0)
        {
            // Extra jump
            body.velocity = new Vector2(body.velocity.x, jumpPower);
            jumpCounter--;
        }

        coyoteCounter = 0;
    }

    private void WallJump()
    {
        float direction = -Mathf.Sign(transform.localScale.x);
        body.velocity = new Vector2(direction * wallJumpX, wallJumpY);
        wallJumpCooldown = 0.2f;
    }

    private bool isGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return hit.collider != null;
    }

    private bool onWall()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return hit.collider != null;
    }

    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded() && !onWall();
    }
}