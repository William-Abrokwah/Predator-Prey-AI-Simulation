// Eat moss patch the caribou is standing on
public class EatMossAction : GoapAction 
{
    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.AtMoss, true);
        Postconditions.Set(Fact.LowEnergy, false);
    }

    public override ActionStatus Run()
    {
        return ActionStatus.Succeeded; // temporary
    }
}