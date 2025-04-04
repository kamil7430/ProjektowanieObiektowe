namespace ProjektowanieObiektowe.Effects.ElixirEffects;

public class AntidoteElixirEffect : BaseElixirEffect
{
    public AntidoteElixirEffect() : base(default, default, String.Empty) { }

    public override PlayerStats? GetEffects() => null;

    public override void Update(int turn) { }

    public override bool IsAntidoteEffect() => true;
}