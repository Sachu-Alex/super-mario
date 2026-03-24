using UnityEngine;
using System.Collections;

/// <summary>
/// Classic "?" block. Hit from below to release a coin or power-up.
/// </summary>
public class QuestionBlock : MonoBehaviour
{
    [Header("Contents")]
    [SerializeField] private bool        givesCoin  = true;
    [SerializeField] private GameObject  powerUpPrefab;
    [SerializeField] private int         coinCount  = 1;

    [Header("Sprites")]
    [SerializeField] private Sprite      activeSprite;
    [SerializeField] private Sprite      usedSprite;

    [Header("Animation")]
    [SerializeField] private float       bumpHeight  = 0.3f;
    [SerializeField] private float       bumpDuration= 0.12f;

    private SpriteRenderer sr;
    private bool           used;

    private void Awake() => sr = GetComponent<SpriteRenderer>();

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (used) return;
        // Check hit from below
        if (!col.gameObject.CompareTag("Player")) return;

        ContactPoint2D contact = col.GetContact(0);
        if (contact.normal.y < -0.5f)   // normal pointing down → player hit from below
            StartCoroutine(Bump());
    }

    private IEnumerator Bump()
    {
        used = true;

        Vector3 origin = transform.position;
        Vector3 peak   = origin + Vector3.up * bumpHeight;
        float   t      = 0;

        // Go up
        while (t < bumpDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(origin, peak, t / bumpDuration);
            yield return null;
        }
        // Come down
        t = 0;
        while (t < bumpDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(peak, origin, t / bumpDuration);
            yield return null;
        }
        transform.position = origin;

        // Spawn contents
        if (givesCoin)
        {
            for (int i = 0; i < coinCount; i++)
                ObjectPoolManager.Instance?.SpawnFromPool("Coin", transform.position + Vector3.up, Quaternion.identity);
            GameManager.Instance?.AddCoin();
            AudioManager.Instance?.PlaySound("Coin");
        }
        else if (powerUpPrefab)
        {
            Instantiate(powerUpPrefab, transform.position + Vector3.up, Quaternion.identity);
        }

        // Mark as used
        if (sr && usedSprite) sr.sprite = usedSprite;
    }
}
