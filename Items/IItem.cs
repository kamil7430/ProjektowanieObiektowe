namespace ProjektowanieObiektowe.Items;

public interface IItem : IMapEntity
{
    public bool IsEquippable();
    public bool IsTwoHanded();
    public bool IsMoney();
    public (int coins, int gold) GetMoneyValue();
    public int Attack();
    public float GetWeight();
    public PlayerStats GetEffects();
}