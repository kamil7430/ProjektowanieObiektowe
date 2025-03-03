namespace ProjektowanieObiektowe.Items.Weapons;

public class Knife : Weapon
{

    public override bool IsTwoHanded() => false;

    public override int Attack()
    {
        throw new NotImplementedException();
    }
    

    public override string ToString() => "Knife";
}