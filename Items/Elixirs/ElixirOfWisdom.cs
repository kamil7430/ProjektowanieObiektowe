using ProjektowanieObiektowe.Effects;
using ProjektowanieObiektowe.Effects.ElixirEffects;

namespace ProjektowanieObiektowe.Items.Elixirs;

public class ElixirOfWisdom : Elixir
{
    public override IElixirEffect Drink()
        => new StaticElixirEffect(
            new() { Wisdom = 15 },
            new() { Wisdom = 25 },
            ToString()
        );

    public override float GetWeight() => 0.7f;

    public override string ToString() => "Elixir of Wisdom";
}
