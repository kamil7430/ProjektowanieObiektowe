namespace ProjektowanieObiektowe.MapBuilders;

public static class Director
{
    public static T Construct<T>(IBuilder<T> builder)
    {
        builder.BuildFilledDungeon();
        builder.AddPaths();
        builder.AddChambers();
        builder.AddMainChamber();
        builder.AddEnemies();
        builder.AddModifiedWeapons();
        builder.AddElixirs();
        return builder.GetResult();
    }
}