namespace ProjektowanieObiektowe.MapBuilders;

public class Director<T>
{
    private IBuilder<T> _builder;

    public Director(IBuilder<T> builder)
    {
        _builder = builder;
    }

    public T Construct()
    {
        _builder.BuildEmptyDungeon();
        _builder.AddMainChamber();
        _builder.AddModifiedWeapons();
        _builder.AddEnemies();
        return _builder.GetResult();
    }
}