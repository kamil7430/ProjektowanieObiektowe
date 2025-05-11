using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class AntidoteElixirEffect : BaseElixirEffect
{
    [JsonConstructor]
    private AntidoteElixirEffect(PlayerStats _stats, PlayerStats _duration, int _start,
        bool _active, string _potionName, bool _disposed)
        : base(_stats, _duration, _start, _active, _potionName, _disposed) { }

    public AntidoteElixirEffect() : base(default, default, String.Empty) { }

    public override PlayerStats? GetEffects() => null;

    public override void Update(int turn) { }

    public override bool IsAntidoteEffect() => true;
}