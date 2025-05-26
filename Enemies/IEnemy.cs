using ProjektowanieObiektowe.Enemies.Monsters;
using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours;

namespace ProjektowanieObiektowe.Enemies;

[JsonDerivedType(typeof(Goblin), 0)]
[JsonDerivedType(typeof(Ork), 1)]
[JsonDerivedType(typeof(Skeleton), 2)]
public interface IEnemy : IMapEntity, IDisposable
{
    [JsonInclude]
    public int Health { get; set; }
    [JsonInclude]
    public int Attack { get; set; }
    [JsonInclude]
    public int Armor { get; set; }
    [JsonInclude]
    public string ShortName { get; set; }
    [JsonIgnore]
    public IEnemyBehaviour Behaviour { get; }

    public void ChangeBehaviour(IEnemyBehaviour behaviour);
}