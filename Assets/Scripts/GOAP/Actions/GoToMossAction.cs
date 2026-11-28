using UnityEngine;

// Walk to nearest moss patch
public class GoToMossAction : GoapAction 
{   
    private Moss targetMoss;  // the moss patch being walked to

    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.MossAvailable, true);
        Postconditions.Set(Fact.AtMoss, true);
    }

    // Find the nearest moss near the caribou and walk there
    public override void Begin()
    {
        targetMoss = caribou.EntityManager.FindNearest<Moss>(transform.position);
        if (targetMoss != null)
        {
            caribou.MoveTo(targetMoss.transform.position);
        }
    }

    public override ActionStatus Run()
    {
        // If the moss is gone, action failed. So the caribou replans.
        if (targetMoss == null)
        {
            return ActionStatus.Failed;
        }

        // Arrived once the caribou's circle overlaps the moss
        return caribou.IsTouching(targetMoss) ? ActionStatus.Succeeded : ActionStatus.Running;
    }

    // Once the action ends, stop walking
    public override void End()
    {
        caribou.StopMoving();
    }
}