using ProjektowanieObiektowe.Effects;
using ProjektowanieObiektowe.Effects.ElixirEffects;

namespace ProjektowanieObiektowe.Items.Elixirs;

public class ElixirOfLuck : Elixir
{
    public override float GetWeight() => 0.4f;

    public override string ToString() => "Elixir of Luck";

    public override IElixirEffect Drink()
        => new DecreasingElixirEffect(
            new() { Luck = 20 },
            new() { Luck = 30 },
            ToString()
        );
}
