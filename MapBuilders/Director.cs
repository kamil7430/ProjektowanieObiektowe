namespace ProjektowanieObiektowe.MapBuilders;

public class Director
{
    private IBuilder _builder;

    public Director(IBuilder builder)
    {
        _builder = builder;
    }

    public object Construct()
    {
        _builder.BuildFilledDungeon();
        _builder.AddPaths();
        _builder.AddMainChamber();
        _builder.AddModifiedWeapons();
        _builder.AddEnemies();
        return _builder.GetResult();
    }
}