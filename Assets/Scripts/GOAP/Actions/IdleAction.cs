using UnityEngine;
using UnityEngine.AI;

// pause or wander nearby
public class IdleAction : GoapAction
{
    [SerializeField] private float wanderRange = 10f; // how far away caribou can wander
    [SerializeField] private float pauseTime = 3f;  // seconds to stand still at the spot

    private float pauseTimer; // time left to pause at the current spot

    protected override void DefineConditions()
    {
        // No preconditions
        Postconditions.Set(Fact.Idling, true);
    }

    // Pick a random walkable point near the caribou and walk there
    public override void Begin()
    {
        pauseTimer = pauseTime;

        Vector2 offset = Random.insideUnitCircle * wanderRange;
        Vector3 candidate = transform.position + new Vector3(offset.x, 0f, offset.y);

        // Find a nearby position on the NavMesh that the caribou can walk to
        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, wanderRange, NavMesh.AllAreas))
        {   
            // Move the caribou toward the valid walkable position
            caribou.MoveTo(hit.position);
        }
    }

    public override ActionStatus Run()
    {
        // If caribou hasn't arrived, action is still running
        if (!caribou.HasArrived)
        {
            return ActionStatus.Running;
        }

        // Caribou has arrived, so start counting down how long it should be pausing
        pauseTimer -= Time.deltaTime;

        // If done pausing, action has succeeded
        if (pauseTimer <= 0f)
        {
            return ActionStatus.Succeeded;
        }

        // Otherwise, action still running
        return ActionStatus.Running;
    }

    // Once the action ends, stop walking
    public override void End()
    {
        caribou.StopMoving();
    }
}