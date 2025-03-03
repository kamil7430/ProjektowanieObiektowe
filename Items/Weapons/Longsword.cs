namespace ProjektowanieObiektowe.Items.Weapons;

public class Longsword : Weapon
{
    public override bool IsTwoHanded() => true;
    
    public override int Attack()
    {
        throw new NotImplementedException();
    }

    public override string ToString() => "Longsword";
}