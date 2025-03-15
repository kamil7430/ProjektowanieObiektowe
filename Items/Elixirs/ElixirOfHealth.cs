namespace ProjektowanieObiektowe.Items.Elixirs;

public class ElixirOfHealth : Elixir
{
    public override float GetWeight() => 0.5f;

    public override PlayerStats GetEffects() => new PlayerStats { Health = 15 };

    public override string ToString() => "Elixir of Health";
}