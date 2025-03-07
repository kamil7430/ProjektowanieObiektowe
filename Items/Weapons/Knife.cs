namespace ProjektowanieObiektowe.Items.Weapons;

public class Knife : Weapon
{
    public override int Attack() => 8;
    
    public override float GetWeight() => 0.5f;

    public override string ToString() => "Knife";
}