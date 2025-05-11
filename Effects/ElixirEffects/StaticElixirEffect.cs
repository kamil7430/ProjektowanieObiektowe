using System.Text;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class StaticElixirEffect : BaseElixirEffect
{
    [JsonConstructor]
    private StaticElixirEffect(PlayerStats _stats, PlayerStats _duration, int _start,
        bool _active, string _potionName, bool _disposed)
        : base(_stats, _duration, _start, _active, _potionName, _disposed) { }

    public StaticElixirEffect(PlayerStats stats, PlayerStats duration, string name) : base(stats, duration, name) { }

    public override PlayerStats? GetEffects() 
    {
        CheckIfDisposed();
        return _active ? _stats : null;
    }

    public override void Update(int turn)
    {
        CheckIfDisposed();
        bool active = false;
        // Boxing structa - refleksja nie potrafi modyfikować pól structów
        object duration = _duration;
        foreach (var propertyInfo in duration.GetType().GetProperties())
        {
            var value = (int)propertyInfo.GetValue(duration);
            if (value != 0)
            {
                value--;
                propertyInfo.SetValue(duration, value);
                if (value > 0)
                    active = true;
            }
        }
        _duration = (PlayerStats)duration;
        if (!active)
            _active = false;
    }
}