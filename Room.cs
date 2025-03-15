using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;
using ProjektowanieObiektowe.Items.Weapons;

namespace ProjektowanieObiektowe;

public class Room
{
    public const int WIDTH = 40;
    public const int HEIGHT = 20;
    private Tile[,] _tiles;
    private (int x, int y) _playerPosition = (0, 0);

    public Room()
    {
        _tiles = new Tile[WIDTH, HEIGHT];
        _tiles[2,2].AddItemToTile(new HeavyWeaponDecorator(new SharpWeaponDecorator(new Axe(), 15)));
    }
    
    public IEnumerable<string> GetMapRows()
    {
        var mapRow = new char[WIDTH];
        for (int j = 0; j < HEIGHT; j++)
        {
            for (int i = 0; i < WIDTH; i++)
                mapRow[i] = _tiles[i, j].GetMapChar();
            if (j == _playerPosition.y)
                mapRow[_playerPosition.x] = '&'; // ten dziwny znak nie działa mi na Win11
            yield return new string(mapRow);
        }
    }
    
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
        if (newPos.x < 0 || newPos.x >= WIDTH || newPos.y < 0 || newPos.y >= HEIGHT)
            return false;
        if (_tiles[newPos.x, newPos.y].IsWall)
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
}