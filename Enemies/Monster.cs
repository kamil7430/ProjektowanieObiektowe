using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours;
using ProjektowanieObiektowe.GameModels;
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
    public IEnemyBehaviour Behaviour { get; protected set; }

    public void ChangeBehaviour(IEnemyBehaviour behaviour)
    {
        Behaviour?.Dispose();
        Behaviour = behaviour;
        GameModel.GetInstance().TurnSubject.AttachNonserializable(behaviour);
    }

    [JsonIgnore] 
    protected bool _disposed;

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
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
                Behaviour?.Dispose();
            _disposed = true;
        }
    }

    ~Monster() => Dispose(false);

    protected void CheckIfDisposed() 
        => ObjectDisposedException.ThrowIf(_disposed, this);
}