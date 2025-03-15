namespace ProjektowanieObiektowe.Items;

public abstract class Elixir : IElixir
{
    public virtual char GetMapChar() => 'E';

    public virtual bool IsEquippable() => false;

    public virtual bool IsTwoHanded() => false;

    public virtual bool IsMoney() => false;

    public virtual (int coins, int gold) GetMoneyValue()
    {
        throw new NotImplementedException();
    }

    public abstract float GetWeight();

    public abstract PlayerStats GetEffects();
}