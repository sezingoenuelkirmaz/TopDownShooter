using System.Collections.Generic;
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
    [SerializeField] private AStarPathfinding pathfinding;
    [SerializeField] private Transform player;

    private const int Wall = 1;
    private const int Floor = 0;

    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private int[,] map;

    private void Start()
    {
        GenerateMap();
    }

    private void GenerateMap()
    {
        map = new int[width, height];
        RandomFill();
        DrawMap();

        if (pathfinding != null)
        {
            pathfinding.ConfigureDungeon(
                wallTilemap, new RectInt(0, 0, width, height));
        }

        PlacePlayer();
    }

    private void RandomFill()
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
                bool isBorder = x == 0 || x == width - 1
                    || y == 0 || y == height - 1;

                map[x, y] = isBorder || rng.Next(0, 100) < fillPercent
                    ? Wall
                    : Floor;
            }
        }
    }

    private void DrawMap()
    {
        groundTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);
                groundTilemap.SetTile(cell, floorTile);

                if (map[x, y] == Wall)
                {
                    wallTilemap.SetTile(cell, wallTile);
                }
            }
        }
    }

    private void PlacePlayer()
    {
        if (player == null)
        {
            return;
        }

        bool[,] visited = new bool[width, height];
        RectInt bounds = new RectInt(0, 0, width, height);
        Vector2Int mapCenter = new Vector2Int(width / 2, height / 2);
        Queue<Vector2Int> pending = new Queue<Vector2Int>();

        int largestRegionSize = 0;
        Vector2Int spawnCell = default;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (visited[x, y] || map[x, y] != Floor)
                {
                    continue;
                }

                Vector2Int closestCell = new Vector2Int(x, y);
                int regionSize = 0;

                visited[x, y] = true;
                pending.Enqueue(closestCell);

                while (pending.Count > 0)
                {
                    Vector2Int current = pending.Dequeue();
                    regionSize++;

                    if ((current - mapCenter).sqrMagnitude
                        < (closestCell - mapCenter).sqrMagnitude)
                    {
                        closestCell = current;
                    }

                    foreach (Vector2Int direction in Directions)
                    {
                        Vector2Int next = current + direction;

                        if (!bounds.Contains(next)
                            || visited[next.x, next.y]
                            || map[next.x, next.y] != Floor)
                        {
                            continue;
                        }

                        visited[next.x, next.y] = true;
                        pending.Enqueue(next);
                    }
                }

                if (regionSize > largestRegionSize)
                {
                    largestRegionSize = regionSize;
                    spawnCell = closestCell;
                }
            }
        }

        if (largestRegionSize == 0)
        {
            Debug.LogWarning("Oyuncu için boş zemin hücresi bulunamadı.");
            return;
        }

        Vector3 position = groundTilemap.GetCellCenterWorld(
            new Vector3Int(spawnCell.x, spawnCell.y, 0));

        position.z = player.position.z;
        player.position = position;
    }
}