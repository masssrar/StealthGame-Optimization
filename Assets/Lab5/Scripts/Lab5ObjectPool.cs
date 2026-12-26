using System.Collections.Generic;
using UnityEngine;

public class Lab5ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int initialSize = 20;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();
    private int totalCreated;

    public int TotalCreated => totalCreated;

    private bool warmed;
    private void WarmUp()
    {
        if (warmed) return;
        warmed = true;
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
            totalCreated++;
        }
    }

    public GameObject Get(Vector3 position)
    {
        WarmUp();
        if (pool.Count == 0)
        {
            GameObject extra = Instantiate(prefab, transform);
            totalCreated++;
            pool.Enqueue(extra);
        }

        GameObject obj = pool.Dequeue();
        obj.transform.position = position;
        obj.SetActive(true);
        return obj;
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}