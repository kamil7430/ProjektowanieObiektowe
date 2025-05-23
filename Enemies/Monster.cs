using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours;
using BindingFlags = System.Reflection.BindingFlags;

namespace ProjektowanieObiektowe.Enemies;

public abstract class Monster : IEnemy
{
    [JsonInclude]
    public string ShortName { get; set; }
    [JsonInclude]
    public int Health { get; set; }
    [JsonInclude]
    public int Attack { get; set; }
    [JsonInclude]
    public int Armor { get; set; }
    [JsonIgnore]
    public IEnemyBehaviour Behaviour { get; set; }

    [JsonConstructor]
    protected Monster(string shortName, int health, int attack, int armor)
    {
        ShortName = shortName;
        Health = health;
        Attack = attack;
        Armor = armor;
    }

    protected Monster() { }

    public char GetMapChar() => 'M';

    public override string ToString() => $"{ShortName} [H: {Health}, D: {Attack}, A: {Armor}]";
}