// Graze or wander nearby
public class IdleAction : GoapAction
{
    protected override void DefineConditions()
    {
        // No preconditions
        Postconditions.Set(Fact.Idling, true);
    }

    public override ActionStatus Run()
    {
        return ActionStatus.Succeeded; // temporary
    }
}