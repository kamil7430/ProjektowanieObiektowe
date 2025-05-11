using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.Items;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe;

public class Room
{
    [JsonInclude]
    public int Width;
    [JsonInclude]
    public int Height;
    [JsonInclude]
    private Tile[,] _tiles;
    [JsonIgnore]
    private (int x, int y) _playerPosition;
    [JsonInclude]
    private int PlayerX
    {
        get => _playerPosition.x;
        set => _playerPosition.x = value;
    }
    [JsonInclude]
    private int PlayerY
    {
        get => _playerPosition.y;
        set => _playerPosition.y = value;
    }

    [JsonConstructor]
    public Room(int Width, int Height, Tile[,] _tiles, int PlayerX, int PlayerY)
    {
        this.Width = Width;
        this.Height = Height;
        this._tiles = _tiles;
        _playerPosition.x = PlayerX;
        _playerPosition.y = PlayerY;
    }
    
    public IEnumerable<string> GetMapRows()
    {
        var mapRow = new char[Width];
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
                mapRow[i] = _tiles[i, j].GetMapChar();
            if (j == _playerPosition.y)
                mapRow[_playerPosition.x] = '&'; // ten dziwny znak nie działa mi na Win11
            yield return new string(mapRow);
        }
    }
    
    public bool PlayerMove(ConsoleKey direction)
    {
        (int x, int y) newPos = _playerPosition;
        switch (direction)
        {
            case ConsoleKey.W:
                newPos.y--;
                break;
            case ConsoleKey.A:
                newPos.x--;
                break;
            case ConsoleKey.S:
                newPos.y++;
                break;
            case ConsoleKey.D:
                newPos.x++;
                break;
            default:
                return false;
        }
        if (newPos.x < 0 || newPos.x >= Width || newPos.y < 0 || newPos.y >= Height)
            return false;
        if (_tiles[newPos.x, newPos.y].IsNotPassable)
            return false;
        _playerPosition = newPos;
        return true;
    }

    public bool IsPlayerNearItems()
        => _tiles[_playerPosition.x, _playerPosition.y].AreItemsOnTile();

    public IEnumerable<IItem> GetItemsNearPlayer()
        => _tiles[_playerPosition.x, _playerPosition.y].GetItemsOnTile();

    public void RemoveItemFromFloor(IItem item)
        => _tiles[_playerPosition.x, _playerPosition.y].RemoveItemFromTile(item);

    public void PutItemOnFloor(IItem item)
        => _tiles[_playerPosition.x, _playerPosition.y].AddItemToTile(item);
    
    public IEnumerable<(char relativePosition, IEnemy enemy)> GetEnemiesNearPlayer()
    {
        if (_playerPosition.x > 0 && _tiles[_playerPosition.x - 1, _playerPosition.y].Enemy != null)
            yield return ('W', _tiles[_playerPosition.x - 1, _playerPosition.y].Enemy!);
        if (_playerPosition.x < Width - 1 && _tiles[_playerPosition.x + 1, _playerPosition.y].Enemy != null)
            yield return ('E', _tiles[_playerPosition.x + 1, _playerPosition.y].Enemy!);
        if (_playerPosition.y > 0 && _tiles[_playerPosition.x, _playerPosition.y - 1].Enemy != null)
            yield return ('N', _tiles[_playerPosition.x, _playerPosition.y - 1].Enemy!);
        if (_playerPosition.y < Height - 1 && _tiles[_playerPosition.x, _playerPosition.y + 1].Enemy != null)
            yield return ('S', _tiles[_playerPosition.x, _playerPosition.y + 1].Enemy!);
    }

    public void RemoveEnemy(IEnemy enemy)
    {
        if (_playerPosition.x > 0 && _tiles[_playerPosition.x - 1, _playerPosition.y].Enemy == enemy)
            _tiles[_playerPosition.x - 1, _playerPosition.y].Enemy = null;
        if (_playerPosition.x < Width - 1 && _tiles[_playerPosition.x + 1, _playerPosition.y].Enemy == enemy)
            _tiles[_playerPosition.x + 1, _playerPosition.y].Enemy = null;
        if (_playerPosition.y > 0 && _tiles[_playerPosition.x, _playerPosition.y - 1].Enemy == enemy)
            _tiles[_playerPosition.x, _playerPosition.y - 1].Enemy = null;
        if (_playerPosition.y < Height - 1 && _tiles[_playerPosition.x, _playerPosition.y + 1].Enemy == enemy)
            _tiles[_playerPosition.x, _playerPosition.y + 1].Enemy = null;
    }
}