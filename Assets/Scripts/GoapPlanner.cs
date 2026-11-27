using System.Collections.Generic;

public static class GoapPlanner
{
    public static List<GoapAction> FindPlan(List<GoapAction> actions, WorldState start, WorldState goal)
    {
        // Create the list of nodes waiting to be explored.
        List<PlanNode> fringe = new List<PlanNode>();
        HashSet<WorldState> exploredStates = new HashSet<WorldState>(); // Set of explored states

        // Add start node to list
        fringe.Add(new PlanNode(start, null, null, 0f, start.CountUnsatisfied(goal)));

        while (fringe.Count > 0)
        {
            // Remove the node with the lowest total estimated cost
            PlanNode current = TakeCheapestNode(fringe);

            // Check if current state satisfies goal state
            if (current.State.Satisfies(goal))
            {
                return BuildPlan(current);
            }

            // Skip states we've already explored
            if (exploredStates.Contains(current.State))
            {
                continue;
            }

            // Remember this state as explored
            exploredStates.Add(current.State);

            // Try all actions that can be used from this state
            foreach (GoapAction actionTaken in actions)
            {   
                // Skip action if can't be taken from this state
                if (!current.State.Satisfies(actionTaken.Preconditions))
                {
                    continue;
                }
                
                // State you get for doing action
                WorldState nextState = current.State.Apply(actionTaken.Postconditions);
                float nextCostFromStart = current.CostFromStart + actionTaken.Cost;

                // Add new plan node to fringe
                fringe.Add(new PlanNode(nextState, current, actionTaken, nextCostFromStart, nextState.CountUnsatisfied(goal)));
            }
        }

        // Goal can't be reached
        return null;
    }

    // Removes and returns the node with the lowest estimated total cost
    private static PlanNode TakeCheapestNode(List<PlanNode> fringe)
    {
        PlanNode cheapest = fringe[0];
        foreach (PlanNode node in fringe)
        {
            // Find the node with the lowest F cost.
            // If two nodes have the same F cost, prioritize the one with the lower H cost.
            if (node.TotalCostEstimate < cheapest.TotalCostEstimate ||
                (node.TotalCostEstimate == cheapest.TotalCostEstimate && 
                    node.CostRemainingEstimate < cheapest.CostRemainingEstimate))
            {
                cheapest = node;
            }
        }
        fringe.Remove(cheapest);
        return cheapest;
    }

    // Retraces path from goal node to the start, collecting the actions
    private static List<GoapAction> BuildPlan(PlanNode goalNode)
    {
        List<GoapAction> plan = new List<GoapAction>();
        for (PlanNode node = goalNode; node.Parent != null; node = node.Parent)
        {
            plan.Add(node.ActionTaken);
        }

        // Reverses plan to get them in order
        plan.Reverse();
        return plan;
    }
}