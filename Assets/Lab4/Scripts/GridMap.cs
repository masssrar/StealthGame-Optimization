using UnityEngine;

public class GridMap
{
    public int width;
    public int height;
    private bool[,] obstacles;

    public GridMap(int w, int h)
    {
        width = w;
        height = h;
        obstacles = new bool[width, height];
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return false;
        return !obstacles[x, y];
    }

    public void ClearArea(int cx, int cy, int radius)
    {
        for (int x = cx - radius; x <= cx + radius; x++)
            for (int y = cy - radius; y <= cy + radius; y++)
                if (x >= 0 && y >= 0 && x < width && y < height)
                    obstacles[x, y] = false;
    }

    public void GenerateRandomObstacles(float density = 0.2f, int seed = 42, int startX = 0, int startY = 0)
    {
        var rng = new System.Random(seed);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                obstacles[x, y] = rng.NextDouble() < density;

        ClearArea(startX, startY, 2);
    }
}