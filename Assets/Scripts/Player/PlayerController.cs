using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private PlayerStats stats;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Wall Detection")]
    [SerializeField] private Transform wallCheckLeft;
    [SerializeField] private Transform wallCheckRight;
    [SerializeField] private float wallCheckDistance = 0.1f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem jumpParticles;
    [SerializeField] private ParticleSystem landParticles;
    [SerializeField] private ParticleSystem runParticles;

    // Components
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // State
    private float horizontalInput;
    private bool jumpPressed;
    private bool jumpHeld;

    private bool isGrounded;
    private bool wasGrounded;
    private bool isTouchingWallLeft;
    private bool isTouchingWallRight;
    private bool isWallSliding;
    private bool hasDoubleJump;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private float invincibilityTimer;

    private int currentHealth;
    private int currentLives;
    private bool isDead;
    private bool isFacingRight = true;

    // Events
    public static event System.Action<int> OnHealthChanged;
    public static event System.Action<int> OnLivesChanged;
    public static event System.Action OnPlayerDied;
    public static event System.Action OnPlayerRespawned;

    // Animator parameter hashes
    private static readonly int AnimSpeed      = Animator.StringToHash("Speed");
    private static readonly int AnimIsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int AnimVelocityY  = Animator.StringToHash("VelocityY");
    private static readonly int AnimIsWallSlide= Animator.StringToHash("IsWallSliding");
    private static readonly int AnimHurt       = Animator.StringToHash("Hurt");
    private static readonly int AnimDie        = Animator.StringToHash("Die");

    private Vector3 spawnPoint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = stats.maxHealth;
        currentLives  = stats.maxLives;
        hasDoubleJump = stats.enableDoubleJump;
        spawnPoint    = transform.position;

        rb.gravityScale = 3f;
    }

    private void Update()
    {
        if (isDead) return;

        GatherInput();
        CheckGrounded();
        CheckWalls();
        HandleCoyoteTime();
        HandleJumpBuffer();
        HandleFlip();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        ApplyMovement();
        ApplyJump();
        ApplyGravityModifiers();
        HandleWallSlide();
    }

    // ─── Input ────────────────────────────────────────────────────────────────

    private void GatherInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        jumpHeld        = Input.GetButton("Jump");

        if (Input.GetButtonDown("Jump"))
        {
            jumpPressed = true;
            jumpBufferCounter = stats.jumpBufferTime;
        }
    }

    // ─── Grounded / Wall ──────────────────────────────────────────────────────

    private void CheckGrounded()
    {
        wasGrounded = isGrounded;
        isGrounded  = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!wasGrounded && isGrounded)
            OnLanded();

        if (isGrounded)
        {
            hasDoubleJump = stats.enableDoubleJump;
            coyoteTimeCounter = stats.coyoteTime;
        }
    }

    private void CheckWalls()
    {
        isTouchingWallLeft  = Physics2D.Raycast(wallCheckLeft.position,  Vector2.left,  wallCheckDistance, groundLayer);
        isTouchingWallRight = Physics2D.Raycast(wallCheckRight.position, Vector2.right, wallCheckDistance, groundLayer);
    }

    // ─── Timers ───────────────────────────────────────────────────────────────

    private void HandleCoyoteTime()
    {
        if (!isGrounded)
            coyoteTimeCounter -= Time.deltaTime;
    }

    private void HandleJumpBuffer()
    {
        if (jumpBufferCounter > 0)
            jumpBufferCounter -= Time.deltaTime;
    }

    // ─── Movement ─────────────────────────────────────────────────────────────

    private void ApplyMovement()
    {
        float targetSpeed  = horizontalInput * stats.moveSpeed;
        float currentSpeed = rb.linearVelocity.x;
        float delta;

        if (isGrounded)
            delta = horizontalInput != 0 ? stats.acceleration : stats.deceleration;
        else
            delta = horizontalInput != 0 ? stats.airAcceleration : stats.airDeceleration;

        float newSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, delta * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newSpeed, rb.linearVelocity.y);
    }

    // ─── Jump ─────────────────────────────────────────────────────────────────

    private void ApplyJump()
    {
        if (jumpBufferCounter <= 0) return;

        bool canJump   = coyoteTimeCounter > 0;
        bool wallJumpL = stats.enableWallSlide && isTouchingWallLeft  && !isGrounded;
        bool wallJumpR = stats.enableWallSlide && isTouchingWallRight && !isGrounded;

        if (canJump)
        {
            ExecuteJump(Vector2.up * stats.jumpForce);
        }
        else if (wallJumpL)
        {
            ExecuteJump(new Vector2( stats.wallJumpForceX, stats.wallJumpForceY));
        }
        else if (wallJumpR)
        {
            ExecuteJump(new Vector2(-stats.wallJumpForceX, stats.wallJumpForceY));
        }
        else if (hasDoubleJump && stats.enableDoubleJump)
        {
            hasDoubleJump = false;
            ExecuteJump(Vector2.up * stats.doubleJumpForce);
        }
    }

    private void ExecuteJump(Vector2 force)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(force, ForceMode2D.Impulse);
        jumpBufferCounter = 0;
        coyoteTimeCounter = 0;
        jumpPressed       = false;

        jumpParticles?.Play();
        AudioManager.Instance?.PlaySound("Jump");
    }

    private void ApplyGravityModifiers()
    {
        float vy = rb.linearVelocity.y;

        if (vy < 0)
        {
            // Falling – apply extra gravity for snappy arc
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (stats.fallGravityMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (vy > 0 && !jumpHeld)
        {
            // Rising but jump released – cut height
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (stats.jumpHoldMultiplier - 1) * Time.fixedDeltaTime;
        }

        // Clamp fall speed
        if (rb.linearVelocity.y < stats.maxFallSpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.maxFallSpeed);
    }

    // ─── Wall Slide ───────────────────────────────────────────────────────────

    private void HandleWallSlide()
    {
        if (!stats.enableWallSlide) return;

        bool onWall = (isTouchingWallLeft && horizontalInput < 0) ||
                      (isTouchingWallRight && horizontalInput > 0);

        isWallSliding = onWall && !isGrounded && rb.linearVelocity.y < 0;

        if (isWallSliding)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,
                Mathf.Max(rb.linearVelocity.y, stats.wallSlideSpeed));
    }

    // ─── Flip ─────────────────────────────────────────────────────────────────

    private void HandleFlip()
    {
        if (horizontalInput > 0 && !isFacingRight) Flip();
        else if (horizontalInput < 0 && isFacingRight) Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }

    // ─── Landing ──────────────────────────────────────────────────────────────

    private void OnLanded()
    {
        landParticles?.Play();
        CameraShake.Instance?.Shake(0.1f, 0.05f);
    }

    // ─── Animator ─────────────────────────────────────────────────────────────

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat(AnimSpeed,       Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool(AnimIsGrounded,   isGrounded);
        animator.SetFloat(AnimVelocityY,   rb.linearVelocity.y);
        animator.SetBool(AnimIsWallSlide,  isWallSliding);
    }

    // ─── Damage / Health ──────────────────────────────────────────────────────

    public void TakeDamage(int amount = 1)
    {
        if (invincibilityTimer > 0 || isDead) return;

        currentHealth -= amount;
        invincibilityTimer = stats.invincibilityDuration;

        animator?.SetTrigger(AnimHurt);
        AudioManager.Instance?.PlaySound("Hurt");
        CameraShake.Instance?.Shake(0.2f, 0.15f);
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
            StartCoroutine(Die());
        else
            StartCoroutine(InvincibilityFlicker());
    }

    private IEnumerator InvincibilityFlicker()
    {
        while (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
        }
        spriteRenderer.enabled = true;
    }

    private IEnumerator Die()
    {
        isDead = true;
        currentLives--;
        OnLivesChanged?.Invoke(currentLives);
        animator?.SetTrigger(AnimDie);
        AudioManager.Instance?.PlaySound("Die");
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * 12f, ForceMode2D.Impulse);

        yield return new WaitForSeconds(1.5f);
        OnPlayerDied?.Invoke();

        if (currentLives > 0)
            Respawn();
        else
            GameManager.Instance?.GameOver();
    }

    public void Respawn()
    {
        isDead         = false;
        currentHealth  = stats.maxHealth;
        invincibilityTimer = stats.invincibilityDuration;
        transform.position = spawnPoint;
        rb.linearVelocity  = Vector2.zero;
        spriteRenderer.enabled = true;
        OnHealthChanged?.Invoke(currentHealth);
        OnPlayerRespawned?.Invoke();
        StartCoroutine(InvincibilityFlicker());
    }

    public void SetSpawnPoint(Vector3 point) => spawnPoint = point;

    // ─── Power-ups ────────────────────────────────────────────────────────────

    public void ApplyPowerUp(PowerUpConfig config)
    {
        StartCoroutine(PowerUpRoutine(config));
    }

    private IEnumerator PowerUpRoutine(PowerUpConfig config)
    {
        float origSpeed = stats.moveSpeed;
        float origJump  = stats.jumpForce;

        stats.moveSpeed  += config.speedBonus;
        stats.jumpForce  += config.jumpBonus;

        AudioManager.Instance?.PlaySound("PowerUp");

        yield return new WaitForSeconds(config.duration);

        stats.moveSpeed = origSpeed;
        stats.jumpForce = origJump;
    }

    // ─── Accessors ────────────────────────────────────────────────────────────

    public int  Health     => currentHealth;
    public int  Lives      => currentLives;
    public bool IsGrounded => isGrounded;
    public bool IsDead     => isDead;
    public bool IsFacingRight => isFacingRight;

    private void OnDrawGizmosSelected()
    {
        if (groundCheck)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
