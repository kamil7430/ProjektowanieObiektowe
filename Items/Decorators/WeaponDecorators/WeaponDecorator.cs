using ProjektowanieObiektowe.Attacks;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators;

public abstract class WeaponDecorator(IWeapon _weapon) : IWeapon
{
    [JsonIgnore]
    protected const int MAX_RANDOM_ATTRIBUTE_EXCL = 21;

    [JsonInclude]
    protected IWeapon _weapon = _weapon;

    public virtual bool IsElixir() => _weapon.IsElixir();
    
    public virtual int Attack() => _weapon.Attack();
    
    public virtual PlayerStats GetEffects() => _weapon.GetEffects();

    public virtual (int coins, int gold) GetMoneyValue() => _weapon.GetMoneyValue();

    public virtual float GetWeight() => _weapon.GetWeight();

    public virtual bool IsEquippable() => _weapon.IsEquippable();

    public virtual bool IsMoney() => _weapon.IsMoney();

    public virtual bool IsTwoHanded() => _weapon.IsTwoHanded();

    public virtual char GetMapChar() => _weapon.GetMapChar();

    public override string ToString() => _weapon.ToString();

    public virtual void Accept(IAttackVisitor visitor) => _weapon.Accept(visitor);
}
