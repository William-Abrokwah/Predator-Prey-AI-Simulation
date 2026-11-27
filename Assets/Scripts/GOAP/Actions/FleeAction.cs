// Run away from nearby wolves
public class FleeAction : GoapAction
{
    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.WolvesNearby, true);
        Postconditions.Set(Fact.WolvesNearby, false);
    }
}