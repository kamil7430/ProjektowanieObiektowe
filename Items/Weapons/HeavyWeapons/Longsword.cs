namespace ProjektowanieObiektowe.Items.Weapons.HeavyWeapons;

public class Longsword : HeavyWeapon
{
    public override int Attack() => 11;
    
    public override float GetWeight() => 9.0f;

    public override string ToString() => "Longsword " + base.ToString();
}