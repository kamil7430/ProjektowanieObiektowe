namespace ProjektowanieObiektowe.Items;

public interface IItem
{
    public char MapChar();
    public bool IsEquipable();
    public bool IsTwoHanded();
    public int Attack();
    public float GetWeight();
    public PlayerStats GetEffects();
}