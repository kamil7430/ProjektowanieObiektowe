using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

namespace ProjektowanieObiektowe.Enemies.Monsters;

public class Ork : Monster
{
    public override string ToString() => ShortName + base.ToString();

    [JsonConstructor]
    public Ork(string ShortName, int Health, int Attack, int Armor)
        : base(ShortName, Health, Attack, Armor) { }

    public Ork()
    {
        Health = Random.Shared.Next(50, 80);
        Attack = Random.Shared.Next(5, 10);
        Armor = Random.Shared.Next(15, 20);
        ShortName = "Ork";
        Behaviour = new FollowPlayerEnemyBehaviour(this, 5);
    }
}