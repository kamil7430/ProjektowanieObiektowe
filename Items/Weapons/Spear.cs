namespace ProjektowanieObiektowe.Items.Weapons;

public class Spear : Weapon
{
    public override bool IsTwoHanded() => false;

    public override int Attack()
    {
        throw new NotImplementedException();
    }
    
    public override float GetWeight() => 4.0f;

    public override string ToString() => "Spear";
}