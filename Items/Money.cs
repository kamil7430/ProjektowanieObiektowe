namespace ProjektowanieObiektowe.Items;

public abstract class Money : IItem
{
    public int Attack()
    {
        throw new NotImplementedException();
    }

    public PlayerStats GetEffects() => default;

    public abstract (int coins, int gold) GetMoneyValue();

    public float GetWeight() => 0;

    public bool IsEquipable() => false;

    public bool IsMoney() => true;

    public bool IsTwoHanded() => false;

    public abstract char MapChar();
}
