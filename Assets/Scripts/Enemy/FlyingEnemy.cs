using UnityEngine;

/// <summary>
/// A second enemy type: a flying enemy that patrols vertically or
/// dives at the player when in range.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class FlyingEnemy : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private EnemyConfig config;

    [Header("Fly Settings")]
    [SerializeField] private float verticalRange   = 3f;
    [SerializeField] private float diveSpeed       = 6f;
    [SerializeField] private float returnSpeed     = 3f;
    [SerializeField] private float detectionAngle  = 60f;

    private Rigidbody2D rb;
    private Collider2D  col;
    private Animator    animator;

    private Vector3  homePosition;
    private int      currentHealth;
    private bool     isDead;
    private bool     isDiving;
    private Transform player;

    private static readonly int AnimFly  = Animator.StringToHash("Fly");
    private static readonly int AnimDive = Animator.StringToHash("Dive");
    private static readonly int AnimDie  = Animator.StringToHash("Die");

    private void Awake()
    {
        rb     = GetComponent<Rigidbody2D>();
        col    = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        rb.gravityScale = 0f;
        homePosition  = transform.position;
        currentHealth = config ? config.maxHealth : 1;
    }

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    private void Update()
    {
        if (isDead) return;

        if (player != null && CanDetectPlayer())
            Dive();
        else
            PatrolVertical();
    }

    private bool CanDetectPlayer()
    {
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist > (config ? config.detectionRange : 5f)) return false;

        Vector2 dir  = (player.position - transform.position).normalized;
        float   angle= Vector2.Angle(Vector2.down, dir);
        return angle <= detectionAngle;
    }

    private void PatrolVertical()
    {
        isDiving = false;
        float y = homePosition.y + Mathf.Sin(Time.time) * verticalRange;
        transform.position = Vector2.MoveTowards(transform.position,
            new Vector2(homePosition.x, y), returnSpeed * Time.deltaTime);
    }

    private void Dive()
    {
        isDiving = true;
        transform.position = Vector2.MoveTowards(transform.position,
            player.position, diveSpeed * Time.deltaTime);
        animator?.SetBool(AnimDive, true);
    }

    private void OnCollisionEnter2D(Collision2D col2D)
    {
        if (isDead) return;
        if (col2D.gameObject.CompareTag("Player"))
        {
            float playerBottom = col2D.transform.position.y - col2D.collider.bounds.extents.y;
            float myTop        = transform.position.y       + col.bounds.extents.y;

            if (playerBottom >= myTop - 0.1f)
            {
                var prb = col2D.gameObject.GetComponent<Rigidbody2D>();
                if (prb) prb.linearVelocity = new Vector2(prb.linearVelocity.x, 10f);
                TakeDamage(1);
            }
            else
            {
                col2D.gameObject.GetComponent<PlayerController>()?.TakeDamage();
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        if (currentHealth <= 0) StartCoroutine(Die());
    }

    private System.Collections.IEnumerator Die()
    {
        isDead = true;
        col.enabled = false;
        rb.gravityScale = 1f;
        animator?.SetTrigger(AnimDie);
        GameManager.Instance?.AddScore(config ? config.scoreValue : 200);
        AudioManager.Instance?.PlaySound("EnemyHit");
        yield return new WaitForSeconds(config ? config.deathDelay : 0.5f);
        Destroy(gameObject);
    }
}
