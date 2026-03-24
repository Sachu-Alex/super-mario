using UnityEngine;
using System.Collections;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpConfig config;
    [SerializeField] private float         moveSpeed = 2f;
    [SerializeField] private ParticleSystem collectParticles;

    private Rigidbody2D rb;
    private bool        collected;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Slide out from block
        rb.linearVelocity = new Vector2(moveSpeed, 0);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        // Reverse on wall hit
        if (col.gameObject.layer == LayerMask.NameToLayer("Ground"))
            rb.linearVelocity = new Vector2(-rb.linearVelocity.x, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        Collect(other.GetComponent<PlayerController>());
    }

    private void Collect(PlayerController player)
    {
        if (player == null) return;
        collected = true;

        player.ApplyPowerUp(config);
        GameEvents.RaisePowerUpCollected(config.displayName);
        AudioManager.Instance?.PlaySound("PowerUp");

        collectParticles?.Play();
        Destroy(gameObject);
    }
}
