using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class PermanentElixirEffect : BaseElixirEffect
{
    [JsonConstructor]
    private PermanentElixirEffect(PlayerStats _stats, PlayerStats _duration, int _start,
        bool _active, string _potionName, bool _disposed)
        : base(_stats, _duration, _start, _active, _potionName, _disposed) { }

    public PermanentElixirEffect(PlayerStats stats) : base(stats, default, String.Empty) { }

    public override PlayerStats? GetEffects() => null;

    public override PlayerStats GetPermanentEffects() => _stats;

    public override void Update(int turn) { }
}
