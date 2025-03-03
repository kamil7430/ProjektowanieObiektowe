namespace ProjektowanieObiektowe.Items;

public abstract class Weapon : IItem
{
    public char MapChar() => 'W';
    public bool IsEquipable() => true;
    public abstract bool IsTwoHanded();
    public abstract int Attack();
    public abstract float GetWeight();
    public PlayerStats GetEffects() => default;
}