using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyController : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private EnemyConfig config;

    [Header("Ground / Edge Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform edgeCheck;
    [SerializeField] private float     groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Particles")]
    [SerializeField] private ParticleSystem defeatParticles;

    // Components
    private Rigidbody2D  rb;
    private Animator     animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D   col;

    // State
    private Vector3  startPosition;
    private int      currentDirection = 1;   // 1 = right, -1 = left
    private bool     isDead;
    private int      currentHealth;
    private Transform player;

    private static readonly int AnimWalk  = Animator.StringToHash("Walk");
    private static readonly int AnimSquish= Animator.StringToHash("Squish");
    private static readonly int AnimDie   = Animator.StringToHash("Die");

    private void Awake()
    {
        rb             = GetComponent<Rigidbody2D>();
        animator       = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col            = GetComponent<Collider2D>();

        currentHealth  = config.maxHealth;
        startPosition  = transform.position;
    }

    private void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj) player = playerObj.transform;
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (config.chasePlayer && player != null &&
            Vector2.Distance(transform.position, player.position) <= config.detectionRange)
            ChasePlayer();
        else
            Patrol();
    }

    // ─── AI ───────────────────────────────────────────────────────────────────

    private void Patrol()
    {
        // Reverse at patrol bounds or edge/wall
        bool atEdge = edgeCheck   != null && !Physics2D.OverlapCircle(edgeCheck.position, groundCheckRadius, groundLayer);
        bool atWall = Physics2D.Raycast(transform.position, Vector2.right * currentDirection, 0.15f, groundLayer);

        float distFromStart = transform.position.x - startPosition.x;
        bool  atBound = (currentDirection > 0 && distFromStart >= config.patrolDistance) ||
                        (currentDirection < 0 && distFromStart <= -config.patrolDistance);

        if (atEdge || atWall || atBound)
            Flip();

        rb.linearVelocity = new Vector2(currentDirection * config.moveSpeed, rb.linearVelocity.y);
    }

    private void ChasePlayer()
    {
        int dir = player.position.x > transform.position.x ? 1 : -1;
        if (dir != currentDirection) Flip();
        rb.linearVelocity = new Vector2(dir * config.moveSpeed * 1.5f, rb.linearVelocity.y);
    }

    private void Flip()
    {
        currentDirection *= -1;
        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }

    // ─── Collision ────────────────────────────────────────────────────────────

    private void OnCollisionEnter2D(Collision2D col2D)
    {
        if (isDead) return;

        if (col2D.gameObject.CompareTag("Player"))
        {
            // Determine if stomped (player above, falling)
            float playerBottom = col2D.transform.position.y - col2D.collider.bounds.extents.y;
            float myTop        = transform.position.y       + col.bounds.extents.y;

            if (playerBottom >= myTop - 0.1f)
            {
                GetStomped(col2D.gameObject);
            }
            else
            {
                col2D.gameObject.GetComponent<PlayerController>()?.TakeDamage();
            }
        }
    }

    private void GetStomped(GameObject playerObj)
    {
        // Bounce player up
        var rb2 = playerObj.GetComponent<Rigidbody2D>();
        if (rb2) rb2.linearVelocity = new Vector2(rb2.linearVelocity.x, 10f);

        TakeDamage(1, playerObj);
    }

    public void TakeDamage(int amount, GameObject source = null)
    {
        if (isDead) return;
        currentHealth -= amount;

        if (currentHealth <= 0)
            StartCoroutine(Die());
        else
            animator?.SetTrigger(AnimSquish);
    }

    private IEnumerator Die()
    {
        isDead = true;
        col.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        animator?.SetTrigger(AnimDie);
        defeatParticles?.Play();
        AudioManager.Instance?.PlaySound("EnemyHit");
        CameraShake.Instance?.Shake(0.1f, 0.08f);

        GameManager.Instance?.AddScore(config.scoreValue);

        // Spawn coin if configured
        if (config.dropCoin)
            ObjectPoolManager.Instance?.SpawnFromPool("Coin", transform.position, Quaternion.identity);

        yield return new WaitForSeconds(config.deathDelay);

        // Return to pool if pooled, else destroy
        ObjectPoolManager.Instance?.ReturnToPool("Enemy", gameObject);
        if (gameObject.activeInHierarchy) Destroy(gameObject);
    }

    // Reset state when retrieved from pool
    public void ResetEnemy()
    {
        isDead           = false;
        currentHealth    = config.maxHealth;
        col.enabled      = true;
        rb.bodyType      = RigidbodyType2D.Dynamic;
        startPosition    = transform.position;
        currentDirection = 1;
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, config ? config.detectionRange : 5f);
        if (groundCheck)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
