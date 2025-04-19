namespace ProjektowanieObiektowe.Enemies.Monsters;

public class Goblin : Monster
{
    public override string ToString() => ShortName + base.ToString();

    public Goblin()
    {
        Health = Random.Shared.Next(30, 60);
        Attack = Random.Shared.Next(5, 15);
        Armor = Random.Shared.Next(10);
        ShortName = "Goblin";
    }
}