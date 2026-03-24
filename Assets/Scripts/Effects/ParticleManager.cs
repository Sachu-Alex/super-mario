using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// One-stop shop for spawning one-shot particle effects from anywhere.
/// Pre-populate the effects list in the Inspector.
/// </summary>
public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance { get; private set; }

    [System.Serializable]
    public class EffectEntry
    {
        public string          name;
        public ParticleSystem  prefab;
        public int             poolSize = 5;
    }

    [SerializeField] private List<EffectEntry> effects;

    private Dictionary<string, Queue<ParticleSystem>> pools;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        pools = new Dictionary<string, Queue<ParticleSystem>>();

        foreach (var entry in effects)
        {
            var queue = new Queue<ParticleSystem>();
            for (int i = 0; i < entry.poolSize; i++)
            {
                var ps = Instantiate(entry.prefab, transform);
                ps.gameObject.SetActive(false);
                queue.Enqueue(ps);
            }
            pools[entry.name] = queue;
        }
    }

    public void Play(string name, Vector3 position, Quaternion rotation = default)
    {
        if (!pools.TryGetValue(name, out var queue) || queue.Count == 0) return;

        var ps = queue.Dequeue();
        ps.transform.SetPositionAndRotation(position, rotation);
        ps.gameObject.SetActive(true);
        ps.Play();

        StartCoroutine(ReturnAfterPlay(name, ps));
    }

    private System.Collections.IEnumerator ReturnAfterPlay(string name, ParticleSystem ps)
    {
        yield return new WaitForSeconds(ps.main.duration + ps.main.startLifetime.constantMax);
        ps.Stop();
        ps.gameObject.SetActive(false);
        pools[name].Enqueue(ps);
    }
}
