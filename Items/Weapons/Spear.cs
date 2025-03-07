namespace ProjektowanieObiektowe.Items.Weapons;

public class Spear : Weapon
{
    public override int Attack() => 10;
    
    public override float GetWeight() => 4.0f;

    public override string ToString() => "Spear";
}