using System.Data;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DungeonGenerator : MonoBehaviour
{
    [SerializeField] private int width = 50;
    [SerializeField] private int height = 30;
    [SerializeField, Range(0, 100)] private int fillPercent = 45;
    [SerializeField] private int seed;
    [SerializeField] private bool useRandomSeed = true;
    [SerializeField] private int smoothIterations = 5;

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
        RandomFill();      // 1. step 

        for (int i = 0; i < smoothIterations; i++)
    {
        SmoothMap();       // 2. step
    }

        DrawMap();         // 3. step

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

    void SmoothMap()
    {
        int[,] newMap = new int[width , height];

        for (int x = 0; x < width; x++)
        {

           for (int y = 0; y < height; y++)
        
        {
            int walls = GetSurroundingWallCount(x, y); 
            // check every position and count their wall neighbours

            if (walls > 4)
            {
                newMap[x, y] = Wall;       // if greater then 4 make them a wall as well
            }
            else if (walls < 4)
            {
                newMap[x, y] = Floor;     // if smaller then 4 assign it to floor
            
            }
            else
            {
                newMap[x, y] = map[x, y];  // if equal to 4, no changes
            }
        }

    }
        
        map = newMap;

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