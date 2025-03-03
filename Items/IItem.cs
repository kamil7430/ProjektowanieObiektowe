namespace ProjektowanieObiektowe.Items;

public interface IItem
{
    public bool IsEquipable();
    public bool IsTwoHanded();
    public int Attack();
    public PlayerStats GetEffects();
}