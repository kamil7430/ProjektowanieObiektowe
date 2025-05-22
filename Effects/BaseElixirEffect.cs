using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using System.Text;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Effects;

public abstract class BaseElixirEffect : IElixirEffect
{
    [JsonInclude]
    protected PlayerStats _stats;
    [JsonInclude]
    protected PlayerStats _duration;
    [JsonInclude]
    protected int _start;
    [JsonInclude]
    protected bool _active;
    [JsonInclude]
    protected string _potionName;
    [JsonInclude]
    protected bool _disposed;

    [JsonConstructor]
    protected BaseElixirEffect(PlayerStats _stats, PlayerStats _duration, int _start,
        bool _active, string _potionName, bool _disposed)
    {
        this._stats = _stats;
        this._duration = _duration;
        this._start = _start;
        this._active = _active;
        this._potionName = _potionName;
        this._disposed = _disposed;
    }

    protected BaseElixirEffect(PlayerStats stats, PlayerStats duration, string name)
    {
        _stats = stats;
        _duration = duration;
        _start = GameModel.GetInstance().Turn;
        _active = true;
        _potionName = name;
        GameModel.GetInstance().TurnSubject.AttachSerializable(this);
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
                GameModel.GetInstance().TurnSubject.DetachSerializable(this);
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