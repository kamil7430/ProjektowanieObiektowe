using System.Reflection;
using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators;

namespace ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

public class MapBuilder : IBuilder<Room>
{
    private const int ROOM_WIDTH = 41;
    private const int ROOM_HEIGHT = 21;
    private const int MIN_CHAMBERS_INCL = 3;
    private const int MAX_CHAMBERS_EXCL = 7;
    private const int MIN_CHAMBER_SIZE_INCL = 2;
    private const int MAX_CHAMBER_SIZE_EXCL = 7;
    private const int MIN_MAIN_CHAMBER_SIZE_INCL = 6;
    private const int MAX_MAIN_CHAMBER_SIZE_EXCL = 11;
    private const int CHANCE_ITEM_ONE_TO = 4;
    private const int CHANCE_WEAPON_ONE_TO = 8;
    private const int CHANCE_MODIFIED_WEAPON_ONE_TO = 16;
    private const int CHANCE_ELIXIR_ONE_TO = 8;
    private const int MAX_MODIFIERS = 3;
    private const int CHANCE_ENEMY_ONE_TO = 16;
    private readonly Tile[,] _tiles = new Tile[ROOM_WIDTH, ROOM_HEIGHT];
    private readonly Random _random = new();
    
    public void BuildEmptyDungeon()
    {
        for (int i = 0; i < ROOM_WIDTH; i++)
            for (int j = 0; j < ROOM_HEIGHT; j++)
                _tiles[i, j] = new(false);
    }

    public void BuildFilledDungeon()
    {
        for (int i = 0; i < ROOM_WIDTH; i++)
            for (int j = 0; j < ROOM_HEIGHT; j++)
                _tiles[i, j] = new(true);
    }

    private IEnumerable<(int x, int y)> AddPaths_GetUnvisitedNeighbors((int x, int y) p)
    {
        foreach (var (dx, dy) in new[] { (0, -2), (0, 2), (-2, 0), (2, 0) })
        {
            int nx = p.x + dx;
            int ny = p.y + dy;
            if (nx > 0 && nx < ROOM_WIDTH && ny > 0 && ny < ROOM_HEIGHT && _tiles[nx, ny].IsNotPassable)
                yield return (nx, ny);
        }
    }
    
    public void AddPaths()
    {
        Stack<(int x, int y)> stack = new();
        stack.Push((1, 1));
        while (stack.Count > 0)
        {
            var p = stack.Pop();
            var neighbors = AddPaths_GetUnvisitedNeighbors(p).ToList();
            if (neighbors.Count > 0)
            {
                stack.Push(p);
                var neigh = neighbors[_random.Next(neighbors.Count)];
                _tiles[(p.x + neigh.x) / 2, (p.y + neigh.y) / 2].IsWall = false;
                _tiles[neigh.x, neigh.y].IsWall = false;
                stack.Push(neigh);
            }
        }
    }

    public void AddChambers()
    {
        int chambers = _random.Next(MIN_CHAMBERS_INCL, MAX_CHAMBERS_EXCL);
        for (int i = 0; i < chambers; i++)
        {
            int x = _random.Next(ROOM_WIDTH),
                y = _random.Next(ROOM_HEIGHT),
                sizeX = _random.Next(MIN_CHAMBER_SIZE_INCL, MAX_CHAMBER_SIZE_EXCL),
                sizeY = _random.Next(MIN_CHAMBER_SIZE_INCL, MAX_CHAMBER_SIZE_EXCL);
            for (int j = 0; j < sizeX; j++)
            {
                if (x + j >= ROOM_WIDTH) break;
                for (int k = 0; k < sizeY; k++)
                {
                    if (y + k >= ROOM_HEIGHT) break;
                    _tiles[x + j, y + k].IsWall = false;
                }
            }
        }
    }

    public void AddMainChamber()
    {
        int sizeX = _random.Next(MIN_MAIN_CHAMBER_SIZE_INCL, MAX_MAIN_CHAMBER_SIZE_EXCL),
            sizeY = _random.Next(MIN_MAIN_CHAMBER_SIZE_INCL, MAX_MAIN_CHAMBER_SIZE_EXCL),
            x = (ROOM_WIDTH - sizeX) / 2,
            y = (ROOM_HEIGHT - sizeY) / 2;
        for (int i = 0; i < sizeX; i++)
            for (int j = 0; j < sizeY; j++)
                _tiles[x + i, y + j].IsWall = false;
    }

    private IEnumerable<Type> FindAllDerivedTypes(Type baseType)
    {
        var assembly = Assembly.GetAssembly(baseType);
        return assembly?.GetTypes().Where(t => t != baseType &&
            baseType.IsAssignableFrom(t) && !t.IsAbstract) ?? [];
    }
    
    private void AddItemDerivedOf(IEnumerable<Type> typesToAnalyze, IEnumerable<Type>? decoratorsToAnalyze, int chance)
    {
        List<Type> itemTypes = new();
        foreach (var type in typesToAnalyze)
            itemTypes.AddRange(FindAllDerivedTypes(type));
        List<Type>? decoratorTypes = null;
        if (decoratorsToAnalyze != null)
        {
            decoratorTypes = new();
            foreach (var type in decoratorsToAnalyze)
                decoratorTypes.AddRange(FindAllDerivedTypes(type));
        }
        for (int i = 0; i < ROOM_WIDTH; i++)
            for (int j = 0; j < ROOM_HEIGHT; j++)
                if (!_tiles[i, j].IsNotPassable && _random.Next(chance) == 0)
                {
                    var randomType = itemTypes[_random.Next(itemTypes.Count)];
                    var item = Activator.CreateInstance(randomType);
                    if (decoratorTypes != null)
                        for (int k = _random.Next(MAX_MODIFIERS); k >= 0; k--)
                        {
                            var randomDecorator = decoratorTypes[_random.Next(decoratorTypes.Count)];
                            item = Activator.CreateInstance(randomDecorator, [item]);
                        }
                    if (item == null)
                        throw new NullReferenceException();
                    _tiles[i, j].AddItemToTile((IItem)item);
                }
    }

    public void AddItems()
        => AddItemDerivedOf([typeof(Junk), typeof(Money)], null, CHANCE_ITEM_ONE_TO);

    public void AddWeapons()
        => AddItemDerivedOf([typeof(Weapon)], null, CHANCE_WEAPON_ONE_TO);

    public void AddModifiedWeapons()
        => AddItemDerivedOf([typeof(Weapon)], [typeof(WeaponDecorator)], 
            CHANCE_MODIFIED_WEAPON_ONE_TO);

    public void AddElixirs()
        => AddItemDerivedOf([typeof(Elixir)], null, CHANCE_ELIXIR_ONE_TO);

    public void AddEnemies()
    {
        List<Type> enemiesTypes = new();
        foreach(var type in new[] {typeof(Monster)})
            enemiesTypes.AddRange(FindAllDerivedTypes(type));
        for (int i = 0; i < ROOM_WIDTH; i++)
            for (int j = 0; j < ROOM_HEIGHT; j++)
                if (!_tiles[i, j].IsNotPassable && _random.Next(CHANCE_ENEMY_ONE_TO) == 0)
                {
                    var randomType = enemiesTypes[_random.Next(enemiesTypes.Count)];
                    var enemy = Activator.CreateInstance(randomType);
                    if (enemy == null)
                        throw new NullReferenceException();
                    _tiles[i, j].Enemy = (IEnemy)enemy;
                }
    }

    public Room GetResult()
    {
        int x = 0, y = 0;
        while (_tiles[x, y].IsNotPassable)
        {
            x++;
            if (x == ROOM_WIDTH)
            {
                x = 0;
                y++;
                if (y == ROOM_HEIGHT)
                    throw new PlayerNotPlaceableException();
            }
        }
        return new Room(ROOM_WIDTH, ROOM_HEIGHT, _tiles, x, y);
    }
}