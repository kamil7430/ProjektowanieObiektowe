namespace ProjektowanieObiektowe.Items.Weapons;

public class Longsword : IItem
{
    public bool IsEquipable() => true;

    public bool IsTwoHanded() => true;
    
    public int Attack()
    {
        throw new NotImplementedException();
    }

    public PlayerStats GetEffects() => default;

    public override string ToString() => "Longsword";
}