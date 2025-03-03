namespace ProjektowanieObiektowe.Items.Weapons;

public class Axe : Weapon
{
    public override bool IsTwoHanded() => true;
    
    public override int Attack()
    {
        throw new NotImplementedException();
    }

    public override string ToString() => "Axe";
}