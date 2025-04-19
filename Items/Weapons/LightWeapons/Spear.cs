namespace ProjektowanieObiektowe.Items.Weapons.LightWeapons;

public class Spear : LightWeapon
{
    public override int Attack() => 10;
    
    public override float GetWeight() => 4.0f;

    public override string ToString() => "Spear " + base.ToString();
}