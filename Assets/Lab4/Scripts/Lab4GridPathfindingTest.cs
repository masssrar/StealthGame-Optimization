using System.Diagnostics;
using System.Collections.Generic;
using UnityEngine;

public class Lab4GridPathfindingTest : MonoBehaviour
{
    public int mapSize = 20;
    public float obstacleDensity = 0.2f;
    public int targetCount = 5;
    public bool runOnStart = true;

    private GridMap map;
    private Pathfinding pf;
    private PathCache cache;

    private void Start()
    {
        if (runOnStart) Run();
    }

    [ContextMenu("Run Grid Test")]
    public void Run()
    {
        map = new GridMap(mapSize, mapSize);
        map.GenerateRandomObstacles(obstacleDensity, seed: 42, startX: 0, startY: 0);
        pf = new Pathfinding(map);
        cache = new PathCache();

        Vector2Int start = new Vector2Int(0, 0);

        for (int i = 0; i < targetCount; i++)
        {
            Vector2Int goal = new Vector2Int(
                Random.Range(0, mapSize),
                Random.Range(0, mapSize));

            int tries = 0;
            while (!map.IsWalkable(goal.x, goal.y) && tries++ < 1000)
                goal = new Vector2Int(Random.Range(0, mapSize), Random.Range(0, mapSize));

            if (!map.IsWalkable(goal.x, goal.y)) continue;

            var sw = Stopwatch.StartNew();
            var pathA = pf.FindPathAStar(start, goal, out int chkA);
            sw.Stop();
            UnityEngine.Debug.Log($"[A*] Goal {goal}: {sw.Elapsed.TotalMilliseconds:F2} ms, checked {chkA}, path {pathA?.Count ?? 0}");

            sw.Restart();
            var pathD = pf.FindPathDijkstra(start, goal, out int chkD);
            sw.Stop();
            UnityEngine.Debug.Log($"[Dijkstra] Goal {goal}: {sw.Elapsed.TotalMilliseconds:F2} ms, checked {chkD}, path {pathD?.Count ?? 0}");

            if (cache.TryGet(start, goal, out var cached))
                UnityEngine.Debug.Log($"[Cache] Hit {goal}, path {cached.Count}");
            else
            {
                cache.Set(start, goal, pathA);
                UnityEngine.Debug.Log($"[Cache] Miss {goal}, saved");
            }
        }
    }
}