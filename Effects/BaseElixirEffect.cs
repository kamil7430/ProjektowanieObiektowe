using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using System.Text;

namespace ProjektowanieObiektowe.Effects;

public abstract class BaseElixirEffect : IElixirEffect
{
    protected PlayerStats _stats;
    protected PlayerStats _duration;
    protected int _start;
    protected bool _active;
    protected string _potionName;
    protected bool _disposed;
    
    protected BaseElixirEffect(PlayerStats stats, PlayerStats duration, string name)
    {
        _stats = stats;
        _duration = duration;
        _start = GameModel.GetInstance().Turn;
        _active = true;
        _potionName = name;
        GameModel.GetInstance().TurnSubject.Attach(this);
        _disposed = false;
    }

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
                GameModel.GetInstance().TurnSubject.Detach(this);
            _disposed = true;
        }
    }

    ~BaseElixirEffect() => Dispose(false);

    protected void CheckIfDisposed() 
        => ObjectDisposedException.ThrowIf(_disposed, this);

    public abstract PlayerStats? GetEffects();

    public virtual PlayerStats GetPermanentEffects() => default;

    public virtual bool IsAntidoteEffect() => false;
    
    public abstract void Update(int turn);

    public override string ToString()
    {
        CheckIfDisposed();
        StringBuilder builder = new($"{_potionName}: ");
        foreach (var propertyInfo in _duration.GetType().GetProperties())
        {
            var value = (int)propertyInfo.GetValue(_duration);
            if (value != 0)
                builder.Append($"{propertyInfo.Name} += {propertyInfo.GetValue(_stats)} [{propertyInfo.GetValue(_duration)}], ");
        }
        return builder.ToString();
    }
}