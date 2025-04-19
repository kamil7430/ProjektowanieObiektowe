namespace ProjektowanieObiektowe.MapBuilders;

public static class Director
{
    public static T Construct<T>(IBuilder<T> builder)
    {
        builder.BuildEmptyDungeon();
        builder.AddEnemies();
        builder.AddModifiedWeapons();
        builder.AddElixirs();
        return builder.GetResult();
    }
}