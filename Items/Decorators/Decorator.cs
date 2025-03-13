namespace ProjektowanieObiektowe.Items.Decorators;

public abstract class Decorator(IItem item) : IItem
{
    protected IItem _item = item;

    public virtual int Attack() => _item.Attack();

    public virtual PlayerStats GetEffects() => _item.GetEffects();

    public virtual (int coins, int gold) GetMoneyValue() => _item.GetMoneyValue();

    public virtual float GetWeight() => _item.GetWeight();

    public virtual bool IsEquippable() => _item.IsEquippable();

    public virtual bool IsMoney() => _item.IsMoney();

    public virtual bool IsTwoHanded() => _item.IsTwoHanded();

    public virtual char GetMapChar() => _item.GetMapChar();

    public override string ToString() => _item.ToString();
}
