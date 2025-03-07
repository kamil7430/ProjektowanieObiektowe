namespace ProjektowanieObiektowe.Items.Weapons;

public class Axe : Weapon
{
    public override int Attack() => 8;

    public override float GetWeight() => 10.0f;

    public override string ToString() => "Axe";
}