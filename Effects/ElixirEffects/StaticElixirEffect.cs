using System.Text;

namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class StaticElixirEffect : BaseElixirEffect
{
    public StaticElixirEffect(PlayerStats stats, PlayerStats duration, string name) : base(stats, duration, name) { }

    public override PlayerStats? GetEffects() => _active ? _stats : null;

    public override string ToString()
    {
        StringBuilder builder = new($"{_potionName}: ");
        foreach (var propertyInfo in _duration.GetType().GetProperties())
        {
            var value = (int)propertyInfo.GetValue(_duration);
            if (value != 0)
                builder.Append($"{propertyInfo.Name} = {propertyInfo.GetValue(_stats)} [{propertyInfo.GetValue(_duration)}], ");
        }
        return builder.ToString();
    }

    public override void Update(int turn)
    {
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
        {
            _active = false;
        }
    }
}