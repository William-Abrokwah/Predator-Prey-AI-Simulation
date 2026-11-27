public class PlanNode
{
    public WorldState State { get; } // world state at this point in the plan, after action was taken
    public PlanNode Parent { get; }  // node we came from
    public GoapAction ActionTaken { get; } // action taken to get here from Parent
    public float CostFromStart { get; } // g : the total cost of the actions from the start to here
    public float CostRemainingEstimate { get; } // h : heuristic estimate of the cost still needed

    // f = g + h : Heuristic estimate of entire plan
    public float TotalCostEstimate => CostFromStart + CostRemainingEstimate;

    public PlanNode(WorldState state, PlanNode parent, GoapAction actionTaken, float costFromStart, float costRemainingEstimate)
    {
        State = state;
        Parent = parent;
        ActionTaken = actionTaken;
        CostFromStart = costFromStart;
        CostRemainingEstimate = costRemainingEstimate;
    }
}