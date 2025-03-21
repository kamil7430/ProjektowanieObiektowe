using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Enemies;

namespace ProjektowanieObiektowe;

public class Tile
{
    private IEnemy? _enemy;
    private List<IItem>? _items;
    public bool IsWall { private get; set; }
    public bool IsNotPassable { get => IsWall || _enemy != null; }

    public Tile(bool isWall, IEnemy? enemy = null, IEnumerable<IItem>? items = null)
    {
        IsWall = isWall;
        _enemy = enemy;
        _items = items?.ToList();
    }

    public bool AreItemsOnTile() => _items?.Count > 0;

    public IEnumerable<IItem> GetItemsOnTile() => _items ?? [];

    public void RemoveItemFromTile(IItem item) => _items?.Remove(item);

    public void AddItemToTile(IItem item)
    {
        if (_items == null)
            _items = [];
        _items.Add(item);
    }

    public char GetMapChar()
    {
        if (IsNotPassable)
            return '\u2588';
        if (_enemy != null)
            return _enemy.GetMapChar();
        if (_items?.Count > 0)
            return _items.First().GetMapChar();
        return ' ';
    }
}