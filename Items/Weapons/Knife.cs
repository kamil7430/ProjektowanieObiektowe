namespace ProjektowanieObiektowe.Items.Weapons;

public class Knife : Weapon
{

    public override bool IsTwoHanded() => false;

    public override int Attack() => 5;
    
    public override float GetWeight() => 0.5f;

    public override string ToString() => "Knife";
}