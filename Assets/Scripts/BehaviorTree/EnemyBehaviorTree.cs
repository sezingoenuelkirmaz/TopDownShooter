using System.Collections.Generic;
using UnityEngine;

public class EnemyBehaviorTree : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float detectionRange = 5f;

    [SerializeField] private string currentBehavior;

    private BTNode root;

    private void Start()
    {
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

    private void Update()
    {
        if (player == null)
            return;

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
        return NodeState.Running;
    }

    private NodeState Chase()
    {
        currentBehavior = "Chase";
        return NodeState.Running;
    }

    private NodeState Patrol()
    {
        currentBehavior = "Patrol";
        return NodeState.Running;
    }

    public void SetPlayer(Transform player)
    {
        this.player = player;
    }
}