using System.Collections.Generic;
using UnityEngine;

public class PathCache
{
    private readonly Dictionary<long, List<Vector2Int>> cache = new Dictionary<long, List<Vector2Int>>();

    private long Key(Vector2Int a, Vector2Int b)
        => ((long)a.x << 48) ^ ((long)a.y << 32) ^ ((long)b.x << 16) ^ (uint)b.y;

    public bool TryGet(Vector2Int a, Vector2Int b, out List<Vector2Int> path)
        => cache.TryGetValue(Key(a, b), out path);

    public void Set(Vector2Int a, Vector2Int b, List<Vector2Int> path)
        => cache[Key(a, b)] = path;

    public void Clear() => cache.Clear();
}