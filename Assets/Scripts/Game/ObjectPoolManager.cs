using UnityEngine;
using System.Collections.Generic;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    [System.Serializable]
    public class Pool
    {
        public string     tag;
        public GameObject prefab;
        public int        size = 10;
    }

    [SerializeField] private List<Pool> pools;

    private Dictionary<string, Queue<GameObject>> poolDictionary;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (var pool in pools)
        {
            var queue = new Queue<GameObject>();
            for (int i = 0; i < pool.size; i++)
            {
                var obj = Instantiate(pool.prefab, transform);
                obj.SetActive(false);
                queue.Enqueue(obj);
            }
            poolDictionary[pool.tag] = queue;
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"[ObjectPool] No pool with tag '{tag}'");
            return null;
        }

        var queue = poolDictionary[tag];

        // If all active, grab oldest and recycle
        if (queue.Count == 0) return null;

        var obj = queue.Dequeue();
        obj.SetActive(true);
        obj.transform.SetPositionAndRotation(position, rotation);

        // Reset poolable components
        obj.GetComponent<IPoolable>()?.OnSpawn();

        return obj;
    }

    public void ReturnToPool(string tag, GameObject obj)
    {
        if (!poolDictionary.ContainsKey(tag)) { Destroy(obj); return; }

        obj.GetComponent<IPoolable>()?.OnDespawn();
        obj.SetActive(false);
        poolDictionary[tag].Enqueue(obj);
    }
}

public interface IPoolable
{
    void OnSpawn();
    void OnDespawn();
}
