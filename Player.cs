using ProjektowanieObiektowe.Items;

namespace ProjektowanieObiektowe;

public class Player
{
    private PlayerStats _baseStats = new();
    public PlayerStats Stats
    {
        get
        {
            PlayerStats stats = _baseStats;
            if (LeftHand != null)
                stats += LeftHand.GetEffects();
            if (RightHand != null)
                stats += RightHand.GetEffects();
            return stats;
        }
        private set => _baseStats = value;
    }
    public List<IItem> Items { get; private set; } = new();
    public IItem? LeftHand { get; private set; } = null;
    public IItem? RightHand { get; private set; } = null;
    public int Gold { get; private set; } = 0;
    public int Coins { get; private set; } = 0;

    public void AddToInventory(IItem item)
        => Items.Add(item);

    public bool RemoveFromInventory(IItem item)
        => Items.Remove(item);
}