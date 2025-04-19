using ProjektowanieObiektowe.Attacks;

namespace ProjektowanieObiektowe.Items;

public abstract class Weapon : IWeapon
{
    public virtual bool IsElixir() => false;
    public virtual char GetMapChar() => 'W';
    public virtual bool IsEquippable() => true;
    public virtual bool IsTwoHanded() => false;
    public virtual bool IsMoney() => false;
    public virtual (int coins, int gold) GetMoneyValue()
    {
        throw new NotImplementedException();
    }
    public abstract int Attack();
    public abstract float GetWeight();
    public virtual PlayerStats GetEffects() => default;
    public abstract void Accept(IAttackVisitor visitor);

    public override string ToString() => "";
}