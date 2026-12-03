using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AStarPathfinding : MonoBehaviour
{
    [SerializeField] private Tilemap walls;
    [SerializeField] private Transform enemyStart;
    [SerializeField] private Transform playerTarget;
    [SerializeField] private RectInt dungeonSearchArea = new RectInt(-3, -2, 7, 5);

    private static readonly Vector3Int[] Directions =
    {
        Vector3Int.up,
        Vector3Int.down,
        Vector3Int.left,
        Vector3Int.right
    };

    private void Start()
    {
        if (walls != null && enemyStart != null && playerTarget != null)
        {
            StartCoroutine(TrackTarget());
        }
    }

    public void ConfigureDungeon(Tilemap wallTilemap, RectInt searchArea)
    {
        walls = wallTilemap;
        dungeonSearchArea = searchArea;
    }

    public bool TryGetNextWaypoint(
        Vector2 from, Vector2 destination, out Vector2 waypoint, bool drawPath = false)
    {
        waypoint = from;

        if (walls == null)
        {
            return false;
        }

        Vector3Int start = walls.WorldToCell(from);
        Vector3Int target = walls.WorldToCell(destination);
        List<Vector3Int> path = FindPath(start, target, dungeonSearchArea);

        if (path.Count == 0)
        {
            return false;
        }

        if (drawPath)
        {
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 startCenter = walls.GetCellCenterWorld(path[i - 1]);
                Vector3 endCenter = walls.GetCellCenterWorld(path[i]);

                Debug.DrawLine(startCenter, endCenter, Color.yellow, 0.6f);
            }
        }

        // Aynı hücredeyse doğrudan hedefe, aksi halde sıradaki hücrenin merkezine git.
        waypoint = path.Count == 1
            ? destination
            : (Vector2)walls.GetCellCenterWorld(path[1]);

        return true;
    }

    private IEnumerator TrackTarget()
    {
        const float speed = 3f;
        WaitForSeconds targetCheckDelay = new WaitForSeconds(0.25f);

        while (true)
        {
            Vector3Int start = walls.WorldToCell(enemyStart.position);
            Vector3Int target = walls.WorldToCell(playerTarget.position);
            List<Vector3Int> path = FindPath(start, target, dungeonSearchArea);

            // path[0] başlangıç hücresi, ilk hareket path[1]'e.
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 nextPosition = walls.GetCellCenterWorld(path[i]);

                while (enemyStart.position != nextPosition)
                {
                    enemyStart.position = Vector3.MoveTowards(
                        enemyStart.position,
                        nextPosition,
                        speed * Time.deltaTime);

                    yield return null;
                }

                if (walls.WorldToCell(playerTarget.position) != target)
                {
                    break;
                }
            }

            yield return targetCheckDelay;
        }
    }

    private List<Vector3Int> FindPath(
        Vector3Int start, Vector3Int target, RectInt searchArea)
    {
        if (!IsWalkable(start, searchArea) || !IsWalkable(target, searchArea))
        {
            return new List<Vector3Int>();
        }

        var open = new List<Vector3Int> { start };
        var distance = new Dictionary<Vector3Int, int> { [start] = 0 };
        var previous = new Dictionary<Vector3Int, Vector3Int>();

        while (open.Count > 0)
        {
            Vector3Int current = open[0];

            foreach (Vector3Int candidate in open)
            {
                if (distance[candidate] + Estimate(candidate, target)
                    < distance[current] + Estimate(current, target))
                {
                    current = candidate;
                }
            }

            if (current == target)
            {
                var path = new List<Vector3Int> { target };

                while (current != start)
                {
                    current = previous[current];
                    path.Add(current);
                }

                path.Reverse();
                return path;
            }

            open.Remove(current);

            foreach (Vector3Int direction in Directions)
            {
                Vector3Int neighbor = current + direction;

                if (!IsWalkable(neighbor, searchArea))
                {
                    continue;
                }

                int newDistance = distance[current] + 1;

                if (distance.TryGetValue(neighbor, out int oldDistance)
                    && oldDistance <= newDistance)
                {
                    continue;
                }

                distance[neighbor] = newDistance;
                previous[neighbor] = current;

                if (!open.Contains(neighbor))
                {
                    open.Add(neighbor);
                }
            }
        }

        return new List<Vector3Int>();
    }

    private bool IsWalkable(Vector3Int cell, RectInt searchArea)
    {
        return searchArea.Contains(new Vector2Int(cell.x, cell.y))
            && !walls.HasTile(cell);
    }

    private static int Estimate(Vector3Int cell, Vector3Int target)
    {
        return Mathf.Abs(cell.x - target.x) + Mathf.Abs(cell.y - target.y);
    }
}