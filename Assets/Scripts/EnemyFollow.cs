using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private AStarPathfinding pathfinding;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float stopDistance = 0.8f;
    [SerializeField] private float attackDistance = 1.5f;
    [SerializeField] private float attackInterval = 1f;

    private const float WaypointTolerance = 0.01f;
    private const float RetryInterval = 0.25f;

    private Rigidbody2D rb;
    private PlayerHealth playerHealth;
    private EnemyBehaviorTree behaviorTree;

    private float nextAttackTime;
    private float nextPathAttempt;
    private Vector2 waypoint;
    private bool hasWaypoint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        behaviorTree = GetComponent<EnemyBehaviorTree>();
    }

    private void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();

            if (behaviorTree != null)
            {
                behaviorTree.SetPlayer(player);
            }
        }
    }

    private void FixedUpdate()
    {
        if (behaviorTree != null && behaviorTree.isActiveAndEnabled)
        {
            return;
        }

        if (player == null || !player.gameObject.activeInHierarchy)
        {
            StopMovement();
            return;
        }

        ChasePlayer();
        DealDamage();
    }

    public void ChasePlayer()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            StopMovement();
            return;
        }

        Vector2 playerPosition = player.position;
        Vector2 direction = playerPosition - rb.position;
        float distance = direction.magnitude;

        if (pathfinding == null)
        {
            rb.linearVelocity = distance > stopDistance
                ? direction.normalized * speed
                : Vector2.zero;
        }
        else
        {
            FollowRoute(playerPosition, distance);
        }
    }

    public void AttackPlayer()
    {
        StopMovement();
        DealDamage();
    }

    private void DealDamage()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            return;
        }

        float distance = Vector2.Distance(rb.position, player.position);

        if (distance <= attackDistance &&
            Time.time >= nextAttackTime &&
            playerHealth != null)
        {
            playerHealth.TakeDamage(1);
            nextAttackTime = Time.time + attackInterval;
        }
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
        hasWaypoint = false;
        nextPathAttempt = 0f;
    }

    private void FollowRoute(Vector2 playerPosition, float distanceToPlayer)
    {
        if (hasWaypoint &&
            (waypoint - rb.position).sqrMagnitude <=
            WaypointTolerance * WaypointTolerance)
        {
            hasWaypoint = false;
        }

        if (!hasWaypoint && Time.time >= nextPathAttempt)
        {
            hasWaypoint = pathfinding.TryGetNextWaypoint(
                rb.position, playerPosition, out waypoint, drawPath: true);

            if (!hasWaypoint)
            {
                nextPathAttempt = Time.time + RetryInterval;
            }
        }

        if (!hasWaypoint)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 offset = waypoint - rb.position;
        float movementDistance = offset.magnitude;

        if ((waypoint - playerPosition).sqrMagnitude <=
            WaypointTolerance * WaypointTolerance)
        {
            movementDistance = Mathf.Min(
                movementDistance,
                Mathf.Max(0f, distanceToPlayer - stopDistance));

            if (movementDistance <= WaypointTolerance)
            {
                hasWaypoint = false;
                nextPathAttempt = Time.time + RetryInterval;
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        float step = Mathf.Min(
            speed * Time.fixedDeltaTime,
            movementDistance);

        rb.linearVelocity =
            offset.normalized * (step / Time.fixedDeltaTime);
    }

    public void SetPlayer(Transform newPlayer)
    {
        player = newPlayer;

        playerHealth = player != null
            ? player.GetComponent<PlayerHealth>()
            : null;

        hasWaypoint = false;
        nextPathAttempt = 0f;

        if (behaviorTree != null)
        {
            behaviorTree.SetPlayer(newPlayer);
        }
    }

    public void SetPathfinding(AStarPathfinding newPathfinding)
    {
        pathfinding = newPathfinding;
        hasWaypoint = false;
        nextPathAttempt = 0f;
    }
}