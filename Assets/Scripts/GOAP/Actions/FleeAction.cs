using UnityEngine;
using UnityEngine.AI;

// Run away from nearby wolves
public class FleeAction : GoapAction
{
    [SerializeField] private float fleeDistance = 12f;  // how far to run before choosing a new escape point
    [SerializeField] private float centerPull = 1f;   // how much fleeing bends toward the map's center

    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.WolvesNearby, true);
        Postconditions.Set(Fact.WolvesNearby, false);
    }
    
    // Pick the first escape point
    public override void Begin()
    {
        RunAwayFromPack();
    }

    public override ActionStatus Run()
    {
        if (caribou.HasArrived)
        {
            RunAwayFromPack();
        }

        return ActionStatus.Running;
    }

    // Once the action ends, stop walking
    public override void End()
    {
        caribou.StopMoving();
    }

    // Walk to a point fleeDistance away, in the direction opposite the pack's center
    private void RunAwayFromPack()
    {
        Vector3 awayFromPack = transform.position - caribou.WolfManager.GetPackCenter();
        awayFromPack.y = 0f;

        Vector3 towardCenter = caribou.PlayArea.Bounds.center - transform.position;
        towardCenter.y = 0f;

        Vector3 fleeDirection = awayFromPack.normalized + towardCenter.normalized * centerPull;
        Vector3 candidate = transform.position + fleeDirection.normalized * fleeDistance;

        // Find a nearby position on the NavMesh that the caribou can walk to
        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
        {
            caribou.MoveTo(hit.position);
        }
    }
}