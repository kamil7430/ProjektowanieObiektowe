using ProjektowanieObiektowe.Attacks;

namespace ProjektowanieObiektowe.Items;

public abstract class Money : IItem, INotWeapon
{
    private const int MAX_RANDOM_AMOUNT_EXCL = 31;
    protected int _amount;

    protected Money(int amount = -1)
    {
        if (amount < 0)
            amount = Random.Shared.Next(MAX_RANDOM_AMOUNT_EXCL);
        _amount = amount;
    }
    
    public virtual bool IsElixir() => false;
    
    public virtual PlayerStats GetEffects() => default;

    public abstract (int coins, int gold) GetMoneyValue();

    public virtual float GetWeight() => 0;

    public virtual bool IsEquippable() => false;

    public virtual bool IsMoney() => true;

    public virtual bool IsTwoHanded() => false;

    public abstract char GetMapChar();

    public virtual void Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
}
