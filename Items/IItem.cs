namespace ProjektowanieObiektowe.Items;

public interface IItem
{
    public char GetMapChar();
    public bool IsEquippable();
    public bool IsTwoHanded();
    public bool IsMoney();
    public (int coins, int gold) GetMoneyValue();
    public int Attack();
    public float GetWeight();
    public PlayerStats GetEffects();
}