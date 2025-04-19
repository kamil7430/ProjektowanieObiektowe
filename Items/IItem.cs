using ProjektowanieObiektowe.Attacks;

namespace ProjektowanieObiektowe.Items;

public interface IItem : IMapEntity
{
    public bool IsElixir();
    public bool IsEquippable();
    public bool IsTwoHanded();
    public bool IsMoney();
    public (int coins, int gold) GetMoneyValue();
    public float GetWeight();
    public PlayerStats GetEffects();
    public void Accept(IAttackVisitor visitor);
}