using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public class Lab4NavMeshTest : MonoBehaviour
{
    public Transform[] targets;
    public bool useCache = true;
    public bool moveAgent = true;

    private NavMeshAgent agent;
    private readonly Dictionary<int, float> cache = new Dictionary<int, float>();

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null) { UnityEngine.Debug.LogError("[Lab4] NavMeshAgent не найден"); return; }
        if (targets == null || targets.Length == 0) { UnityEngine.Debug.LogError("[Lab4] Ќет targets"); return; }

        RunTests(); // первый проход Ч [NavMesh], сохран€ет в кэш
        RunTests(); // второй проход Ч [Cache] Hit

        // јгент визуально идЄт к первой цели
        if (moveAgent && targets[0] != null)
            agent.SetDestination(targets[0].position);
    }

    private void RunTests()
    {
        foreach (Transform target in targets)
        {
            if (target == null) continue;

            if (!NavMesh.SamplePosition(target.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                UnityEngine.Debug.LogWarning($"[Lab4] {target.name} вне NavMesh");
                continue;
            }

            Vector3 goal = hit.position;
            int key = target.GetInstanceID();

            if (useCache && cache.TryGetValue(key, out float savedMs))
            {
                UnityEngine.Debug.Log($"[Cache] Hit {target.name}, saved {savedMs:F2} ms");
                continue;
            }

            var path = new NavMeshPath();
            var sw = Stopwatch.StartNew();
            bool found = NavMesh.CalculatePath(agent.transform.position, goal, NavMesh.AllAreas, path);
            sw.Stop();

            float ms = (float)sw.Elapsed.TotalMilliseconds;
            float length = 0f;
            if (found && path.corners.Length > 1)
            {
                for (int i = 0; i < path.corners.Length - 1; i++)
                    length += Vector3.Distance(path.corners[i], path.corners[i + 1]);
            }

            UnityEngine.Debug.Log($"[NavMesh] {target.name}: {ms:F2} ms, path {length:F1} m, found {found}");
            if (useCache) cache[key] = ms;
        }
    }
}