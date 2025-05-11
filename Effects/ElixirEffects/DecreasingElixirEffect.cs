using System;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class DecreasingElixirEffect : BaseElixirEffect
{
    [JsonInclude]
    private int _turnsElapsed;
    [JsonInclude]
    private int _maxDuration;
    [JsonInclude]
    private PlayerStats _baseStats;
    [JsonInclude]
    private PlayerStats _baseDuration;

    [JsonConstructor]
    private DecreasingElixirEffect(PlayerStats _stats, PlayerStats _duration, int _start,
        bool _active, string _potionName, bool _disposed, int _turnsElapsed, int _maxDuration,
        PlayerStats _baseStats, PlayerStats _baseDuration)
        : base(_stats, _duration, _start, _active, _potionName, _disposed) 
    {
        this._turnsElapsed = _turnsElapsed;
        this._maxDuration = _maxDuration;
        this._baseStats = _baseStats;
        this._baseDuration = _baseDuration;
    }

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
