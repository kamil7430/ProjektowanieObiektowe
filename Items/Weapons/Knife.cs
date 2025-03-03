namespace ProjektowanieObiektowe.Items.Weapons;

public class Knife : IItem
{
    public bool IsEquipable() => true;

    public bool IsTwoHanded() => false;

    public int Attack()
    {
        throw new NotImplementedException();
    }

    public PlayerStats GetEffects() => default;

    public override string ToString() => "Knife";
}