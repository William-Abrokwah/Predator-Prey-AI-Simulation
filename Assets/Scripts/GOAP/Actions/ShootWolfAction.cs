// Use a rifle to eliminate one visible wolf and the shot scares the others away
public class ShootWolfAction : GoapAction
{
    protected override void DefineConditions()
    {
        Preconditions.Set(Fact.HasRifle, true);
        Preconditions.Set(Fact.WolfVisible, true);

        Postconditions.Set(Fact.WolvesNearby, false); // The gunshot scatters the pack
        Postconditions.Set(Fact.HasRifle, false); // Each rifle works only once
    }

    public override ActionStatus Run()
    {
        return ActionStatus.Succeeded; // temporary
    }
}