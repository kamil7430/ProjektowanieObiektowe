using ProjektowanieObiektowe.Attacks;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items;

public abstract class Money : IItem, INotWeapon
{
    [JsonIgnore]
    private const int MAX_RANDOM_AMOUNT_EXCL = 31;
    [JsonInclude]
    protected int _amount;

    [JsonConstructor]
    protected Money(int _amount = -1)
    {
        if (_amount < 0)
            _amount = Random.Shared.Next(MAX_RANDOM_AMOUNT_EXCL);
        this._amount = _amount;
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
