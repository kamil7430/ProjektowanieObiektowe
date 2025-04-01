using ProjektowanieObiektowe.Effects;
using ProjektowanieObiektowe.Effects.ElixirEffects;

namespace ProjektowanieObiektowe.Items.Elixirs;

public class ElixirOfHealth : Elixir
{
    public override float GetWeight() => 0.5f;

    public override string ToString() => "Elixir of Health";

    public override IElixirEffect Drink()
        => new StaticElixirEffect(
            new() { Health = 15 },
            new() { Health = 25 },
            ToString()
        );
}