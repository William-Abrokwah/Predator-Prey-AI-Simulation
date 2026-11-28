using UnityEngine;

// Eat moss patch the caribou is standing on
public class EatMossAction : GoapAction 
{
    [SerializeField] private float eatTime = 1.5f; // seconds spent eating 
    [SerializeField] private float energyRestored = 0.6f; // energy gained from one patch

    private Moss moss;  // the patch being eaten
    private float eatTimer; // seconds to eat

    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.AtMoss, true);
        Postconditions.Set(Fact.LowEnergy, false);
    }

    // Find the moss being stood on and start the eating time
    public override void Begin()
    {
        moss = caribou.EntityManager.FindNearest<Moss>(transform.position);
        eatTimer = eatTime;
    }

    // Eat moss
    public override ActionStatus Run()
    {
        // The moss disappeared mid-meal (the other caribou ate it first)
        if (moss == null)
        {
            return ActionStatus.Failed;
        }

        eatTimer -= Time.deltaTime;
        if (eatTimer > 0f)
        {
            return ActionStatus.Running;
        }

        // If finished eating, gain energy and remove the moss from the world
        caribou.RestoreEnergy(energyRestored);
        caribou.EntityManager.Consume(moss);
        return ActionStatus.Succeeded;
    }
}