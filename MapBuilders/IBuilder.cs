namespace ProjektowanieObiektowe.MapBuilders;

public interface IBuilder
{
    public void BuildEmptyDungeon();
    public void BuildFilledDungeon();
    public void AddPaths();
    public void AddChambers();
    public void AddMainChamber();
    public void AddItems();
    public void AddWeapons();
    public void AddModifiedWeapons();
    public void AddElixirs();
    public void AddEnemies();
    public object GetResult();
}