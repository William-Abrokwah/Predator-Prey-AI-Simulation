// Walk to nearest moss patch
public class GoToMossAction : GoapAction 
{
    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.MossAvailable, true);
        Postconditions.Set(Fact.AtMoss, true);
    }

    public override ActionStatus Run()
    {
        return ActionStatus.Succeeded; // temporary
    }
}