using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Enemies;
using System.Text.Json.Serialization;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe;

public class Tile
{
    [JsonInclude]
    public IEnemy? Enemy { get; set; }
    [JsonInclude]
    private List<IItem>? _items;
    [JsonInclude]
    public bool IsWall { get; set; }
    [JsonIgnore]
    public bool IsNotPassable => IsWall || Enemy != null;

    [JsonConstructor]
    public Tile(bool IsWall, IEnemy? Enemy = null, List<IItem>? _items = null)
    {
        this.IsWall = IsWall;
        this.Enemy = Enemy;
        this._items = _items;
    }

    public void RemoveEnemy()
    {
        Enemy?.Dispose();
        Enemy = null;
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