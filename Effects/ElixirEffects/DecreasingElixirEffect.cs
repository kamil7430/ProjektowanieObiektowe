using System;

namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class DecreasingElixirEffect : BaseElixirEffect
{
    private int _turnsElapsed;
    private int _maxDuration;
    private PlayerStats _baseStats;
    private PlayerStats _baseDuration;

    public DecreasingElixirEffect(PlayerStats stats, PlayerStats duration, string name) : base(stats, duration, name) 
    {
        _turnsElapsed = 0;
        _maxDuration = 0;
        _baseStats = stats;
        _baseDuration = duration;
        foreach (var propertyInfo in _duration.GetType().GetProperties())
        {
            var dura = (int)propertyInfo.GetValue(_duration);
            if (dura > _maxDuration)
                _maxDuration = dura;
        }
    }

    public override PlayerStats? GetEffects()
    {
        CheckIfDisposed();
        return _active ? _stats : null;
    }

    public override void Update(int turn)
    {
        CheckIfDisposed();
        _turnsElapsed++;
        if (_turnsElapsed >= _maxDuration)
            _active = false;
        object duration = new PlayerStats();
        object stats = new PlayerStats();
        foreach (var propertyInfo in _duration.GetType().GetProperties())
        {
            var dura = (int)propertyInfo.GetValue(_duration);
            if (dura > 0)
            {
                dura--;
                var baseStat = (int)propertyInfo.GetValue(_baseStats);
                var baseDura = (int)propertyInfo.GetValue(_baseDuration);
                propertyInfo.SetValue(duration, dura);
                propertyInfo.SetValue(stats, baseStat * dura / baseDura);
            }
        }
        _duration = (PlayerStats)duration;
        _stats = (PlayerStats)stats;
    }
}
