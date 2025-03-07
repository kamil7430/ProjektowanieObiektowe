namespace ProjektowanieObiektowe.Items.Weapons;

public class Longsword : Weapon
{
    public override int Attack() => 11;
    
    public override float GetWeight() => 9.0f;

    public override string ToString() => "Longsword";
}