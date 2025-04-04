using ProjektowanieObiektowe.Effects;
using ProjektowanieObiektowe.Effects.ElixirEffects;

namespace ProjektowanieObiektowe.Items.Elixirs;

public class Antidote : Elixir
{
    public override float GetWeight() => 1.1f;

    public override string ToString() => "Antidote";

    public override IElixirEffect Drink() => new AntidoteElixirEffect();
}