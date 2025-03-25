namespace ProjektowanieObiektowe.MapBuilders;

public static class Director
{
    public static T Construct<T>(IBuilder<T> builder)
    {
        builder.BuildFilledDungeon();
        builder.AddPaths();
        builder.AddMainChamber();
        builder.AddModifiedWeapons();
        builder.AddItems();
        builder.AddEnemies();
        builder.AddChambers();
        return builder.GetResult();
    }
}