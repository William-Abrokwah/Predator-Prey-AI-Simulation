// Walk to the nearest rifle
public class GoToRifleAction : GoapAction
{
    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.RifleAvailable, true);
        Postconditions.Set(Fact.HasRifle, true);
    }

    public override ActionStatus Run()
    {
        return ActionStatus.Succeeded; // temporary
    }
}