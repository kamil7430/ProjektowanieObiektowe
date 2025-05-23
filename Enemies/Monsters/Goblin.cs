using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

namespace ProjektowanieObiektowe.Enemies.Monsters;

public class Goblin : Monster
{
    public override string ToString() => ShortName + base.ToString();

    [JsonConstructor]
    public Goblin(string ShortName, int Health, int Attack, int Armor) 
        : base(ShortName, Health, Attack, Armor) { }

    public Goblin()
    {
        Health = Random.Shared.Next(30, 60);
        Attack = Random.Shared.Next(5, 15);
        Armor = Random.Shared.Next(10);
        ShortName = "Goblin";
        Behaviour = new FollowPlayerEnemyBehaviour(this, 5);
    }
}