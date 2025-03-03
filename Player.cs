using ProjektowanieObiektowe.Items;

namespace ProjektowanieObiektowe;

public class Player
{
    private PlayerStats _stats;
    private List<IItem> _items = new();
    private IItem? _leftHand;
    private IItem? _rightHand;
    private int _gold;
    private int _coins;
}