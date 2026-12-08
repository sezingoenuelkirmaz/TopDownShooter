using System.Collections.Generic;

public class Sequence : BTNode
{
    private List<BTNode> children;

    public Sequence(List<BTNode> children)
    {
        this.children = children;
    }

    public override NodeState Evaluate()
    {
        foreach (BTNode child in children)
        {
            NodeState result = child.Evaluate();

            if (result != NodeState.Success)
            {
                return result;
            }
        }

        return NodeState.Success;
    }
}