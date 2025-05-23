using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

namespace ProjektowanieObiektowe.Enemies.Monsters;

public class Skeleton : Monster
{
    [JsonConstructor]
    public Skeleton(string ShortName, int Health, int Attack, int Armor)
        : base(ShortName, Health, Attack, Armor) { }
    
    public Skeleton()
    {
        Health = Random.Shared.Next(30, 40);
        Attack = Random.Shared.Next(15, 20);
        Armor = Random.Shared.Next(8, 15);
        ShortName = "Skeleton";
        Behaviour = new RunAwayFromPlayerEnemyBehaviour(this, 3);
    }
}