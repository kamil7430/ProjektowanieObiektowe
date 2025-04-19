namespace ProjektowanieObiektowe.Enemies.Monsters;

public class Ork : Monster
{
    public override string ToString() => ShortName + base.ToString();

    public Ork()
    {
        Health = Random.Shared.Next(50, 80);
        Attack = Random.Shared.Next(5, 10);
        Armor = Random.Shared.Next(15, 20);
        ShortName = "Ork";
    }
}