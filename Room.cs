using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Decorators.AttackDecorators;
using ProjektowanieObiektowe.Items.Decorators.StatsDecorators;
using ProjektowanieObiektowe.Items.Junks;
using ProjektowanieObiektowe.Items.Moneys;
using ProjektowanieObiektowe.Items.Weapons;

namespace ProjektowanieObiektowe;

public class Room
{
    private const int _width = 40;
    private const int _height = 20;
    private readonly List<(int x, int y)> _walls;
    private List<(int x, int y, IItem item)> _items;
    private (int x, int y) _playerPosition = (0, 0);

    public Room()
    {
        _walls = [];
        for (int i = 0; i < _height; i++) // Mapa zdefiniowana statycznie
            for (int j = 0; j < _width; j++)
                if ((i * j) % 4 == 2)
                    _walls.Add((j, i));
        _items = [(8, 8, new Gold()), (4, 8, new Coin()), (5, 0, new LuckyDecorator(new SharpDecorator(new Axe()))), (0, 3, new Poppy()), (4, 4, new LuckyDecorator(new Knife()))];
    }

    public IEnumerable<string> GetMapRows()
    {
        var map = new char[_width, _height];
        for (int i = 0; i < _width; i++)
            for (int j = 0; j < _height; j++)
                map[i, j] = ' ';
        foreach (var c in _walls)
            map[c.x, c.y] = '\u2588';
        foreach (var c in _items)
            map[c.x, c.y] = c.item.MapChar();
        map[_playerPosition.x, _playerPosition.y] = '&'; // ten dziwny znak nie działa mi na Win11
        var toReturn = new char[_width];
        for (int i = 0; i < _height; i++)
        {
            for (int j = 0; j < _width; j++)
                toReturn[j] = map[j, i];
            yield return new string(toReturn);
        }
    }
    
    public (int x, int y) GetPlayerPosition() => _playerPosition;
    
    public bool PlayerMove(char direction)
    {
        (int x, int y) newPos = _playerPosition;
        switch (direction)
        {
            case 'w':
                newPos.y--;
                break;
            case 'a':
                newPos.x--;
                break;
            case 's':
                newPos.y++;
                break;
            case 'd':
                newPos.x++;
                break;
            default:
                return false;
        }
        if (newPos.x < 0 || newPos.x >= _width || newPos.y < 0 || newPos.y >= _height)
            return false;
        if (_walls.Contains((newPos.x, newPos.y)))
            return false;
        _playerPosition = newPos;
        return true;
    }

    public bool IsPlayerNearItems()
        => _items.Where(c => c.x == _playerPosition.x && c.y == _playerPosition.y).Any();

    public IEnumerable<IItem> GetItemsNearPlayer()
    {
        foreach (var c in _items)
            if (c.x == _playerPosition.x && c.y == _playerPosition.y)
                yield return c.item;
    }

    public bool RemoveItemFromFloor(IItem item)
        => _items.Remove((_playerPosition.x, _playerPosition.y, item));

    public void PutItemOnFloor(IItem item)
        => _items.Add((_playerPosition.x, _playerPosition.y, item));
}