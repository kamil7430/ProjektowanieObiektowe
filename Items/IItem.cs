namespace ProjektowanieObiektowe.Items;

public interface IItem
{
    public char MapChar() => 'I';
    public bool IsEquipable();
    public bool IsTwoHanded();
    public int Attack();
    public PlayerStats GetEffects();
}