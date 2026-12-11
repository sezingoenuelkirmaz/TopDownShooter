using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyFollow))]
public class EnemyBehaviorTree : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float detectionRange = 5f;

    [SerializeField] private string currentBehavior;

    private BTNode root;
    private EnemyFollow enemyFollow;

    private void Start()
    {
        enemyFollow = GetComponent<EnemyFollow>();

        root = new Selector(new List<BTNode>
        {
            new Sequence(new List<BTNode>
            {
                new ConditionNode(IsInAttackRange),
                new ActionNode(Attack)
            }),

            new Sequence(new List<BTNode>
            {
                new ConditionNode(IsInDetectionRange),
                new ActionNode(Chase)
            }),

            new ActionNode(Patrol)
        });
    }

    private void FixedUpdate()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            enemyFollow.StopMovement();
            return;
        }

        root.Evaluate();
    }

    private bool IsInAttackRange()
    {
        return Vector2.Distance(transform.position, player.position)
            <= attackRange;
    }

    private bool IsInDetectionRange()
    {
        return Vector2.Distance(transform.position, player.position)
            <= detectionRange;
    }

    private NodeState Attack()
    {
        currentBehavior = "Attack";
        enemyFollow.AttackPlayer();

        return NodeState.Running;
    }

    private NodeState Chase()
    {
        currentBehavior = "Chase";
        enemyFollow.ChasePlayer();

        return NodeState.Running;
    }

    private NodeState Patrol()
    {
        currentBehavior = "Patrol";
        enemyFollow.StopMovement();

        return NodeState.Running;
    }

    public void SetPlayer(Transform player)
    {
        this.player = player;
    }

    public string CurrentBehavior => currentBehavior;
}