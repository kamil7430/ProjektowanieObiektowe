namespace ProjektowanieObiektowe.MapBuilders;

public static class Director
{
    public static T Construct<T>(IBuilder<T> builder)
    {
        builder.BuildFilledDungeon();
        builder.AddChambers();
        builder.AddPaths();
        builder.AddModifiedWeapons();
        builder.AddMainChamber();
        builder.AddElixirs();
        builder.AddWeapons();
        builder.AddEnemies();
        return builder.GetResult();
    }
}