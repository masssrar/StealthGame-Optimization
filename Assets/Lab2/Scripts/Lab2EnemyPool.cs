using System.Collections.Generic;
using UnityEngine;

public class Lab2EnemyPool : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int initialSize = 5;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();
    private readonly List<GameObject> activeEnemies = new List<GameObject>();

    public int TotalCreated { get; private set; }
    public int PoolCount => pool.Count;
    public int ActiveCount => activeEnemies.Count;

    private void Start()
    {
        for (int i = 0; i < initialSize; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, transform);
            enemy.SetActive(false);
            pool.Enqueue(enemy);
            TotalCreated++;
        }

        Debug.Log($"[Lab2] Pool initialized: {initialSize} enemies");
    }

    public GameObject GetEnemy(Vector3 position)
    {
        if (pool.Count == 0)
        {
            GameObject extra = Instantiate(enemyPrefab, transform);
            extra.SetActive(false);
            pool.Enqueue(extra);
            TotalCreated++;
            Debug.Log($"[Lab2] Pool expanded. Total created: {TotalCreated}");
        }

        GameObject enemy = pool.Dequeue();
        enemy.transform.position = position;
        enemy.SetActive(true);
        activeEnemies.Add(enemy);
        return enemy;
    }

    public void ReturnEnemy(GameObject enemy)
    {
        if (enemy == null) return;

        if (!activeEnemies.Remove(enemy)) return;
        enemy.SetActive(false);
        pool.Enqueue(enemy);
    }

    public void ReturnAll()
    {
        while (activeEnemies.Count > 0)
        {
            int last = activeEnemies.Count - 1;
            var enemy = activeEnemies[last];
            activeEnemies.RemoveAt(last);
            if (!enemy) continue;
            enemy.SetActive(false);
            pool.Enqueue(enemy);
        }
    }

    public void LogStats()
    {
        Debug.Log($"[Lab2] Pool stats — TotalCreated: {TotalCreated}, Pool: {pool.Count}, Active: {activeEnemies.Count}");
    }
}