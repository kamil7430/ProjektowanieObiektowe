namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class PermanentElixirEffect : BaseElixirEffect
{
    public PermanentElixirEffect(PlayerStats stats) : base(stats, default, String.Empty) { }

    public override PlayerStats? GetEffects() => null;

    public override PlayerStats GetPermanentEffects() => _stats;

    public override void Update(int turn) { }
}
