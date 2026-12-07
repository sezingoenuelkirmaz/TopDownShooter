using UnityEngine;
using UnityEngine.Tilemaps;

public class DungeonGenerator : MonoBehaviour
{
    [SerializeField] private int width = 50;
    [SerializeField] private int height = 30;
    [SerializeField, Range(0, 100)] private int fillPercent = 45;
    [SerializeField] private int seed;
    [SerializeField] private bool useRandomSeed = true;

    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private TileBase floorTile;
    [SerializeField] private TileBase wallTile;

    // A* integration (Zeren)
    [SerializeField] private AStarPathfinding pathfinding;

    private int[,] map;
    private const int Wall = 1;
    private const int Floor = 0;

    void Start()
    {
        GenerateMap();
    }

    void GenerateMap()
    {
        map = new int[width, height];
        RandomFill();
        DrawMap();

        // A* integration (Zeren): tell the pathfinding where the walls are
        if (pathfinding != null)
        {
            pathfinding.ConfigureDungeon(wallTilemap, new RectInt(0, 0, width, height));
        }
    }

    void RandomFill()
    {
        if (useRandomSeed)
        {
            seed = System.Environment.TickCount;
        }

        System.Random rng = new System.Random(seed);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    map[x, y] = Wall;
                }
                else
                {
                    if (rng.Next(0, 100) < fillPercent)
                    {
                        map[x, y] = Wall;
                    }
                    else
                    {
                        map[x, y] = Floor;
                    }
                }
            }
        }
    }

    void DrawMap()
    {
        groundTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                // fill all with floor tiles first for a satisfactory appearance
                
                groundTilemap.SetTile(pos, floorTile);

                if (map[x, y] == Wall)
                {
                    wallTilemap.SetTile(pos, wallTile);
                }
            }
        }
    }

    int GetSurroundingWallCount(int x, int y)
    {
        int wallCount = 0;

        for (int nx = x - 1; nx <= x + 1; nx++)
        {
            for (int ny = y - 1; ny <= y + 1; ny++)
            {
                // 1. if not the middle cell, check it
                if (nx != x || ny != y)
                {
                    // 2. if out of bounds, count it as a wall
                    if (nx < 0 || nx >= width || ny < 0 || ny >= height)
                    {
                        wallCount++;
                        continue;
                    }

                    // 3. in bounds: count it if it is a wall
                    if (map[nx, ny] == Wall)
                    {
                        wallCount++;
                    }
                }
            }
        }

        return wallCount;
    }
}