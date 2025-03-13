namespace ProjektowanieObiektowe.Items;

public abstract class Money : IItem
{
    public virtual int Attack()
    {
        throw new NotImplementedException();
    }

    public virtual PlayerStats GetEffects() => default;

    public abstract (int coins, int gold) GetMoneyValue();

    public virtual float GetWeight() => 0;

    public virtual bool IsEquippable() => false;

    public virtual bool IsMoney() => true;

    public virtual bool IsTwoHanded() => false;

    public abstract char GetMapChar();
}
