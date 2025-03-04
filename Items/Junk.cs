namespace ProjektowanieObiektowe.Items;

public abstract class Junk : IItem
{
    public char MapChar() => 'J';
    public bool IsEquipable() => false;
    public bool IsTwoHanded() => false;
    public bool IsMoney() => false;
    public (int coins, int gold) GetMoneyValue()
    {
        throw new NotImplementedException();
    }
    public int Attack() => 0;
    public abstract float GetWeight();
    public PlayerStats GetEffects() => default;
}