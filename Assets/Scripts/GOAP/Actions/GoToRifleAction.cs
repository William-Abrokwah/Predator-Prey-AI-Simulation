// Walk to the nearest rifle
public class GoToRifleAction : GoapAction
{
    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.RifleAvailable, true);
        Postconditions.Set(Fact.HasRifle, true);
    }
}