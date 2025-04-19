namespace ProjektowanieObiektowe.Enemies;

public interface IEnemy : IMapEntity
{
    public int Health { get; set; }
    public int Attack { get; set; }
    public int Armor { get; set; }
    public string ShortName { get; set; }
}