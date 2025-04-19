namespace ProjektowanieObiektowe.Items.Weapons.LightWeapons;

public class Knife : LightWeapon
{
    public override int Attack() => 8;
    
    public override float GetWeight() => 0.5f;

    public override string ToString() => "Knife " + base.ToString();
}