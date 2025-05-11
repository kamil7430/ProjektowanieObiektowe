using ProjektowanieObiektowe.Attacks;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators;

public abstract class ItemDecorator(IItem _item) : IItem
{
    [JsonIgnore]
    protected const int MAX_RANDOM_ATTRIBUTE_EXCL = 21;

    [JsonInclude]
    protected IItem _item = _item;

    public virtual bool IsElixir() => _item.IsElixir();

    public virtual PlayerStats GetEffects() => _item.GetEffects();

    public virtual (int coins, int gold) GetMoneyValue() => _item.GetMoneyValue();

    public virtual float GetWeight() => _item.GetWeight();

    public virtual bool IsEquippable() => _item.IsEquippable();

    public virtual bool IsMoney() => _item.IsMoney();

    public virtual bool IsTwoHanded() => _item.IsTwoHanded();

    public virtual char GetMapChar() => _item.GetMapChar();

    public override string ToString() => _item.ToString();

    public virtual void Accept(IAttackVisitor visitor) => _item.Accept(visitor);
}
