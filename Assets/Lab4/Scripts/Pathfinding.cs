using System.Collections.Generic;
using UnityEngine;

public class Pathfinding
{
    public class Node
    {
        public int x, y;
        public int g, h, f;
        public Node parent;
    }

    private GridMap map;
    private readonly int[] dx = { 1, -1, 0, 0 };
    private readonly int[] dy = { 0, 0, 1, -1 };

    public Pathfinding(GridMap map)
    {
        this.map = map;
    }

    private int Heuristic(int x1, int y1, int x2, int y2)
        => Mathf.Abs(x1 - x2) + Mathf.Abs(y1 - y2);

    public List<Vector2Int> FindPathAStar(Vector2Int start, Vector2Int goal, out int checkedNodes)
    {
        checkedNodes = 0;
        if (!map.IsWalkable(start.x, start.y) || !map.IsWalkable(goal.x, goal.y)) return null;

        var open = new List<Node>();
        var closed = new HashSet<long>();
        var startNode = new Node { x = start.x, y = start.y, g = 0, h = Heuristic(start.x, start.y, goal.x, goal.y) };
        startNode.f = startNode.g + startNode.h;
        open.Add(startNode);

        while (open.Count > 0)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
                if (open[i].f < open[best].f) best = i;

            Node cur = open[best];
            open.RemoveAt(best);
            checkedNodes++;

            if (cur.x == goal.x && cur.y == goal.y)
                return Reconstruct(cur);

            long key = ((long)cur.x << 32) ^ (uint)cur.y;
            if (closed.Contains(key)) continue;
            closed.Add(key);

            for (int d = 0; d < 4; d++)
            {
                int nx = cur.x + dx[d], ny = cur.y + dy[d];
                if (!map.IsWalkable(nx, ny)) continue;

                long nkey = ((long)nx << 32) ^ (uint)ny;
                if (closed.Contains(nkey)) continue;

                open.Add(new Node
                {
                    x = nx,
                    y = ny,
                    g = cur.g + 1,
                    h = Heuristic(nx, ny, goal.x, goal.y),
                    f = cur.g + 1 + Heuristic(nx, ny, goal.x, goal.y),
                    parent = cur
                });
            }
        }
        return null;
    }

    public List<Vector2Int> FindPathDijkstra(Vector2Int start, Vector2Int goal, out int checkedNodes)
    {
        checkedNodes = 0;
        if (!map.IsWalkable(start.x, start.y) || !map.IsWalkable(goal.x, goal.y)) return null;

        var open = new List<Node>();
        var closed = new HashSet<long>();
        open.Add(new Node { x = start.x, y = start.y, g = 0 });

        while (open.Count > 0)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
                if (open[i].g < open[best].g) best = i;

            Node cur = open[best];
            open.RemoveAt(best);
            checkedNodes++;

            if (cur.x == goal.x && cur.y == goal.y)
                return Reconstruct(cur);

            long key = ((long)cur.x << 32) ^ (uint)cur.y;
            if (closed.Contains(key)) continue;
            closed.Add(key);

            for (int d = 0; d < 4; d++)
            {
                int nx = cur.x + dx[d], ny = cur.y + dy[d];
                if (!map.IsWalkable(nx, ny)) continue;

                long nkey = ((long)nx << 32) ^ (uint)ny;
                if (closed.Contains(nkey)) continue;

                open.Add(new Node { x = nx, y = ny, g = cur.g + 1, parent = cur });
            }
        }
        return null;
    }

    private List<Vector2Int> Reconstruct(Node node)
    {
        var path = new List<Vector2Int>();
        while (node != null)
        {
            path.Add(new Vector2Int(node.x, node.y));
            node = node.parent;
        }
        path.Reverse();
        return path;
    }
}