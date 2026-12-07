using System.Collections.Generic;

public class Selector : BTNode
{
    private List<BTNode> children;

    public Selector(List<BTNode> children)
    {
        this.children = children;
    }

    public override NodeState Evaluate()
    {
        foreach (BTNode child in children)
        {
            NodeState result = child.Evaluate();

            if (result != NodeState.Failure)
            {
                return result;
            }
        }

        return NodeState.Failure;
    }
}