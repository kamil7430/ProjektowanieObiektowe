namespace ProjektowanieObiektowe.Items.Weapons;

public class Axe : IItem
{
    public bool IsEquipable() => true;

    public bool IsTwoHanded() => true;
    
    public int Attack()
    {
        throw new NotImplementedException();
    }

    public PlayerStats GetEffects() => default;

    public override string ToString() => "Axe";
}