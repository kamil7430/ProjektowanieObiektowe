using ProjektowanieObiektowe.Attacks;
using ProjektowanieObiektowe.Effects;

namespace ProjektowanieObiektowe.Items;

public abstract class Elixir : IElixir
{
    public virtual bool IsElixir() => true;
    
    public virtual char GetMapChar() => 'E';

    public virtual bool IsEquippable() => false;

    public virtual bool IsTwoHanded() => false;

    public virtual bool IsMoney() => false;

    public virtual (int coins, int gold) GetMoneyValue()
    {
        throw new NotImplementedException();
    }

    public abstract float GetWeight();

    public virtual PlayerStats GetEffects() => default;

    public abstract IElixirEffect Drink();

    public virtual void Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
}