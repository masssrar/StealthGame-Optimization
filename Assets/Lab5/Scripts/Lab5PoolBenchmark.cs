using System.Collections.Generic;
using UnityEngine;

public class Lab5PoolBenchmark : MonoBehaviour
{
    private Lab5ObjectPool owner;
    public GameObject prefab;
    public int count = 200;
    public Lab5ObjectPool pool;

    private readonly List<GameObject> spawned = new List<GameObject>();

    [ContextMenu("Run Pool Benchmark")]
    public void RunPool()
    {
        if (!pool || count < 1) { Debug.Log("Check Pool and Count"); return; }
        Release();
        int createdBefore = pool.TotalCreated;
        owner = pool;
        long before = System.GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < count; i++)
        {
            var obj = pool.Get(RandomPosition());
            spawned.Add(obj);
        }

        long after = System.GC.GetAllocatedBytesForCurrentThread();
        Debug.Log($"[Pool] Spawned {count}, thread allocated {after - before} B, new {pool.TotalCreated-createdBefore}, total created {pool.TotalCreated}");
    }

    [ContextMenu("Run Instantiate Benchmark")]
    public void RunInstantiate()
    {
        Release();
        long before = System.GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < count; i++)
        {
            var obj = Instantiate(prefab, RandomPosition(), Quaternion.identity);
            spawned.Add(obj);
        }

        long after = System.GC.GetAllocatedBytesForCurrentThread();
        Debug.Log($"[Instantiate] Spawned {count}, thread allocated {after - before} B");
    }

    [ContextMenu("Destroy All")]
    public void DestroyAll()
    {
        Release();
        Debug.Log("[Pool] Batch released");
    }

    private void Release()
    {
        foreach (var obj in spawned)
        {
            if (!obj) continue;
            if (owner) owner.Return(obj);
            else Destroy(obj);
        }
        spawned.Clear();
        owner = null;
    }

    private void OnDestroy() => Release();

    private Vector3 RandomPosition()
    {
        return new Vector3(Random.Range(-5f, 5f), 0f, Random.Range(-5f, 5f));
    }
}