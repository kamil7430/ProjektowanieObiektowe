namespace ProjektowanieObiektowe.Items.Weapons;

public class Axe : Weapon
{
    public override bool IsTwoHanded() => true;

    public override int Attack() => 15;

    public override float GetWeight() => 10.0f;

    public override string ToString() => "Axe";
}