namespace ProjektowanieObiektowe;

public interface IItem
{
    public bool IsEquipable();
    public int Attack();
    public PlayerStats GetEffects();
    public string ToString();
}