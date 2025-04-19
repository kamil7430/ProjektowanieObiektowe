using ProjektowanieObiektowe.Attacks;

namespace ProjektowanieObiektowe.Items;

public abstract class Junk : IItem, INotWeapon
{
    public virtual bool IsElixir() => false;
    public virtual char GetMapChar() => 'J';
    public virtual bool IsEquippable() => false;
    public virtual bool IsTwoHanded() => false;
    public virtual bool IsMoney() => false;
    public virtual (int coins, int gold) GetMoneyValue()
    {
        throw new NotImplementedException();
    }
    public abstract float GetWeight();
    public virtual PlayerStats GetEffects() => default;
    public virtual void Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
}