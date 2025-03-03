using ProjektowanieObiektowe.Items;

namespace ProjektowanieObiektowe;

public class Player
{
    public PlayerStats Stats { get; private set; } = new();
    public List<IItem> Items { get; private set; } = new();
    public IItem? LeftHand { get; private set; } = null;
    public IItem? RightHand { get; private set; } = null;
    public int Gold { get; private set; } = 0;
    public int Coins { get; private set; } = 0;
}