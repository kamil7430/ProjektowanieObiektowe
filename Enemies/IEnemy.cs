using ProjektowanieObiektowe.Enemies.Monsters;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Enemies;

[JsonDerivedType(typeof(Goblin), 0)]
[JsonDerivedType(typeof(Ork), 1)]
public interface IEnemy : IMapEntity
{
    public int Health { get; set; }
    public int Attack { get; set; }
    public int Armor { get; set; }
    public string ShortName { get; set; }
}