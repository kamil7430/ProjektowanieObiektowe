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
        _builder.AddItems();
        _builder.AddModifiedWeapons();
        _builder.AddElixirs();
        return _builder.GetResult();
    }
}