using System.Collections.Generic;
using UnityEngine;

public class Lab5PoolBenchmark : MonoBehaviour
{
    public GameObject prefab;
    public int count = 200;
    public Lab5ObjectPool pool;

    private readonly List<GameObject> spawned = new List<GameObject>();

    [ContextMenu("Run Pool Benchmark")]
    public void RunPool()
    {
        spawned.Clear();
        long before = System.GC.GetTotalMemory(false);

        for (int i = 0; i < count; i++)
        {
            var obj = pool.Get(RandomPosition());
            spawned.Add(obj);
        }

        long after = System.GC.GetTotalMemory(false);
        Debug.Log($"[Pool] Spawned {count}, GC delta {(after - before) / 1024} KB, total created {pool.TotalCreated}");
    }

    [ContextMenu("Run Instantiate Benchmark")]
    public void RunInstantiate()
    {
        spawned.Clear();
        long before = System.GC.GetTotalMemory(false);

        for (int i = 0; i < count; i++)
        {
            var obj = Instantiate(prefab, RandomPosition(), Quaternion.identity);
            spawned.Add(obj);
        }

        long after = System.GC.GetTotalMemory(false);
        Debug.Log($"[Instantiate] Spawned {count}, GC delta {(after - before) / 1024} KB");
    }

    [ContextMenu("Destroy All")]
    public void DestroyAll()
    {
        foreach (var obj in spawned)
            if (obj != null) Destroy(obj);
        spawned.Clear();
        Debug.Log("[Benchmark] Destroyed all");
    }

    private Vector3 RandomPosition()
    {
        return new Vector3(Random.Range(-5f, 5f), 0f, Random.Range(-5f, 5f));
    }
}