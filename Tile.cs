using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Enemies;

namespace ProjektowanieObiektowe;

public class Tile
{
    public IEnemy? Enemy { get; set; }
    private List<IItem>? _items;
    public bool IsWall { private get; set; }
    public bool IsNotPassable => IsWall || Enemy != null;

    public Tile(bool isWall, IEnemy? enemy = null, IEnumerable<IItem>? items = null)
    {
        IsWall = isWall;
        Enemy = enemy;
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
        if (IsWall)
            return '\u2588';
        if (Enemy != null)
            return Enemy.GetMapChar();
        if (_items?.Count > 0)
            return _items.First().GetMapChar();
        return ' ';
    }
}