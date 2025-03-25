namespace ProjektowanieObiektowe.MapBuilders;

public static class Director
{
    public static T Construct<T>(IBuilder<T> builder)
    {
        builder.BuildEmptyDungeon();
        builder.AddMainChamber();
        builder.AddModifiedWeapons();
        builder.AddEnemies();
        return builder.GetResult();
    }
}