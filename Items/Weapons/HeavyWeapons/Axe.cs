namespace ProjektowanieObiektowe.Items.Weapons.HeavyWeapons;

public class Axe : HeavyWeapon
{
    public override int Attack() => 8;

    public override float GetWeight() => 10.0f;

    public override string ToString() => "Axe " + base.ToString();
}