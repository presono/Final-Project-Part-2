using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance { get; private set; }

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new();

    // initialize singleton instance
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // spawn/reuse pooled prefab instance
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;

        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Queue<GameObject>();

        GameObject obj = null;
        while (pools[prefab].Count > 0 && obj == null)
        {
            obj = pools[prefab].Dequeue();
        }

        if (obj == null)
        {
            obj = Instantiate(prefab, position, rotation, transform);
            instanceToPrefab[obj] = prefab;
        }
        else
        {
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }

        foreach (var poolable in obj.GetComponents<IPoolable>())
            poolable.OnSpawnFromPool();

        return obj;
    }

    // return object to pool or destroy if not pooled
    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;

        foreach (var poolable in obj.GetComponents<IPoolable>())
            poolable.OnReturnToPool();

        obj.SetActive(false);

        if (instanceToPrefab.TryGetValue(obj, out GameObject prefab))
        {
            if (!pools.ContainsKey(prefab))
                pools[prefab] = new Queue<GameObject>();

            pools[prefab].Enqueue(obj);
        }
        else
        {
            Destroy(obj);
        }
    }
}