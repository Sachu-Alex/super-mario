using UnityEngine;
using System.Collections;

public class Coin : MonoBehaviour, IPoolable
{
    [Header("Animation")]
    [SerializeField] private float bobSpeed     = 2f;
    [SerializeField] private float bobAmplitude = 0.15f;
    [SerializeField] private ParticleSystem collectParticles;

    private Vector3 startPos;
    private bool    collected;

    private void OnEnable()
    {
        startPos  = transform.position;
        collected = false;
    }

    private void Update()
    {
        // Idle bob animation
        float y = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        Collect();
    }

    private void Collect()
    {
        collected = true;
        GameManager.Instance?.AddCoin();
        AudioManager.Instance?.PlaySound("Coin");

        if (collectParticles)
        {
            collectParticles.transform.parent = null;
            collectParticles.Play();
        }

        ObjectPoolManager.Instance?.ReturnToPool("Coin", gameObject);
        if (gameObject.activeInHierarchy) StartCoroutine(DelayedDestroy());
    }

    private IEnumerator DelayedDestroy()
    {
        yield return new WaitForEndOfFrame();
        gameObject.SetActive(false);
    }

    // IPoolable
    public void OnSpawn()  { collected = false; startPos = transform.position; }
    public void OnDespawn() { }
}
