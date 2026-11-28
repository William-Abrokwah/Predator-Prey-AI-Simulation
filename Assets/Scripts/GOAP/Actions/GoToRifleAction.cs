using UnityEngine;

// Walk to the nearest rifle
public class GoToRifleAction : GoapAction
{   
    private Rifle targetRifle; // the rifle being walked to

    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.RifleAvailable, true);
        Postconditions.Set(Fact.HasRifle, true);
    }

    // Find the nearest rifle and walk there
    public override void Begin()
    {
        targetRifle = caribou.EntityManager.FindNearest<Rifle>(transform.position);
        if (targetRifle != null)
        {
            caribou.MoveTo(targetRifle.transform.position);
        }
    }

    public override ActionStatus Run()
    {
        // The rifle is gone, so replan
        if (targetRifle == null)
        {
            return ActionStatus.Failed;
        }

        // Passing over the rifle picks it up
        if (caribou.IsTouching(targetRifle))
        {
            caribou.PickUpRifle();
            caribou.EntityManager.Consume(targetRifle);
            return ActionStatus.Succeeded;
        }
        return ActionStatus.Running;
    }

    // Once the action ends, stop walking
    public override void End()
    {
        caribou.StopMoving();
    }
}