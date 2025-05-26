using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.Items;
using System.Text.Json.Serialization;
using ProjektowanieObiektowe.GameControllers;

namespace ProjektowanieObiektowe;

public class Room
{
    [JsonInclude]
    public int Width { get; private set; }
    [JsonInclude]
    public int Height { get; private set; }
    [JsonInclude]
    private Tile[,] _tiles;
    [JsonInclude]
    public Player?[] Players { get; private set; }
    [JsonIgnore] 
    private Dictionary<IEnemy, (int x, int y)>? _enemiesPositions = null;

    [JsonConstructor]
    public Room(int Width, int Height, Tile[,] _tiles, Player?[]? Players = null)
    {
        this.Width = Width;
        this.Height = Height;
        this._tiles = _tiles;
        this.Players = Players ?? new Player?[ServerController.MAX_PLAYERS];
    }

    public List<(int x, int y)> GetPath((int x, int y) from, (int x, int y) to, int distance)
    {
        if (_tiles[from.x, from.y].IsWall || _tiles[to.x, to.y].IsWall)
            throw new InvalidOperationException();

        List<(int x, int y)> currentPath = [];
        List<(int x, int y)>? pathToReturn = null;

        BFS(from, 0);

        return pathToReturn ?? throw new InvalidOperationException();

        void BFS((int x, int y) pos, int dist)
        {
            if (pathToReturn != null)
                return;
            if (pos == to)
            {
                currentPath.Add(pos);
                pathToReturn = new(currentPath);
                return;
            }
            if (dist == distance)
                return;
            currentPath.Add(pos);
            if (pos.x > 0 && !currentPath.Contains((pos.x - 1, pos.y)) && !_tiles[pos.x - 1, pos.y].IsNotPassable)
            {
                BFS((pos.x - 1, pos.y), dist + 1);
                if (pathToReturn != null)
                    return;
            }
            if (pos.x < Width - 1 && !currentPath.Contains((pos.x + 1, pos.y)) && !_tiles[pos.x + 1, pos.y].IsNotPassable)
            {
                BFS((pos.x + 1, pos.y), dist + 1);
                if (pathToReturn != null)
                    return;
            }
            if (pos.y > 0 && !currentPath.Contains((pos.x, pos.y - 1)) && !_tiles[pos.x, pos.y - 1].IsNotPassable)
            {
                BFS((pos.x, pos.y - 1), dist + 1);
                if (pathToReturn != null)
                    return;
            }
            if (pos.y < Height - 1 && !currentPath.Contains((pos.x, pos.y + 1)) && !_tiles[pos.x, pos.y + 1].IsNotPassable)
            {
                BFS((pos.x, pos.y + 1), dist + 1);
                if (pathToReturn != null)
                    return;
            }
            currentPath.Remove(pos);
        }
    }

    public SortedList<int, int> GetPlayersWithinDistance((int x, int y) position, int distance)
    {
        if (_tiles[position.x, position.y].IsWall)
            throw new InvalidOperationException();

        SortedList<int, int> players = [];
        var visited = new bool[Width, Height];
        Queue<((int x, int y) position, int distance)> queue = [];
        visited[position.x, position.y] = true;
        queue.Enqueue((position, 0));

        while (queue.Count > 0)
        {
            var (pos, dist) = queue.Dequeue();
            for (int i = 0; i < Players.Length; i++)
                if (Players[i] != null && Players[i]!.PlayerPosition == pos)
                {
                    players.Add(dist, i);
                    break;
                }
            if (dist == distance)
                continue;
            if (pos.x > 0 && !visited[pos.x - 1, pos.y] && !_tiles[pos.x - 1, pos.y].IsNotPassable)
            {
                visited[pos.x - 1, pos.y] = true;
                queue.Enqueue(((pos.x - 1, pos.y), dist + 1));
            }
            if (pos.x < Width - 1 && !visited[pos.x + 1, pos.y] && !_tiles[pos.x + 1, pos.y].IsNotPassable)
            {
                visited[pos.x + 1, pos.y] = true;
                queue.Enqueue(((pos.x + 1, pos.y), dist + 1));
            }
            if (pos.y > 0 && !visited[pos.x, pos.y - 1] && !_tiles[pos.x, pos.y - 1].IsNotPassable)
            {
                visited[pos.x, pos.y - 1] = true;
                queue.Enqueue(((pos.x, pos.y - 1), dist + 1));
            }
            if (pos.y < Height - 1 && !visited[pos.x, pos.y + 1] && !_tiles[pos.x, pos.y + 1].IsNotPassable)
            {
                visited[pos.x, pos.y + 1] = true;
                queue.Enqueue(((pos.x, pos.y + 1), dist + 1));
            }
        }
        return players;
    }

    public Dictionary<IEnemy, (int x, int y)> GetEnemiesPositions()
    {
        if (_enemiesPositions == null)
        {
            _enemiesPositions = [];
            for (int i = 0; i < Width; i++)
                for (int j = 0; j < Height; j++)
                    if (_tiles[i, j].Enemy != null)
                        _enemiesPositions[_tiles[i, j].Enemy!] = (i, j);
        }
        return _enemiesPositions;
    }

    public bool MoveEnemy(IEnemy enemy, int x, int y)
    {
        if (_tiles[x, y].IsNotPassable)
            return false;
        var oldPosition = GetEnemiesPositions()[enemy];
        _tiles[oldPosition.x, oldPosition.y].Enemy = null;
        _tiles[x, y].Enemy = enemy;
        _enemiesPositions![enemy] = (x, y);
        return true;
    }

    public IEnumerable<(int x, int y)> GetPassableTilesNear(IEnemy enemy)
    {
        var position = GetEnemiesPositions()[enemy];
        if (position.x > 0 && !_tiles[position.x - 1, position.y].IsNotPassable)
            yield return (position.x - 1, position.y);
        if (position.x < Width - 1 && !_tiles[position.x + 1, position.y].IsNotPassable)
            yield return (position.x + 1, position.y);
        if (position.y > 0 && !_tiles[position.x, position.y - 1].IsNotPassable)
            yield return (position.x, position.y - 1);
        if (position.y < Height - 1 && !_tiles[position.x, position.y + 1].IsNotPassable)
            yield return (position.x, position.y + 1);
    }
    
    public int GetPlayersCount()
        => Players.Count(x => x != null);

    public IEnumerable<int> GetPlayersIndexes()
    {
        for (int i = 0; i < Players.Length; i++)
            if (Players[i] != null)
                yield return i;
    }
    
    public IEnumerable<string> GetMapRows()
    {
        var map = new char[Width, Height];
        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
                map[i, j] = _tiles[i, j].GetMapChar();
        int playerCount = 1;
        for (int i = 0; i < ServerController.MAX_PLAYERS; i++)
            if (Players[i] != null)
                map[Players[i].PlayerPosition.x, Players[i].PlayerPosition.y] = playerCount++.ToString()[0];
        for (int i = 0; i < Height; i++)
            yield return new string(Enumerable.Range(0, Width).Select(x => map[x, i]).ToArray());
    }

    public bool PlayerMove(int id, ConsoleKey direction)
    {
        (int x, int y) newPos = Players[id].PlayerPosition;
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
        Players[id].PlayerPosition = newPos;
        return true;
    }

    public bool IsPlayerNearItems(int id)
        => _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y].AreItemsOnTile();

    public IEnumerable<IItem> GetItemsNearPlayer(int id)
        => _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y].GetItemsOnTile();

    public void RemoveItemFromFloor(int id, IItem item)
        => _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y].RemoveItemFromTile(item);

    public void PutItemOnFloor(int id, IItem item)
        => _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y].AddItemToTile(item);
    
    public IEnumerable<(char relativePosition, IEnemy enemy)> GetEnemiesNearPlayer(int id)
    {
        if (Players[id].PlayerPosition.x > 0 && _tiles[Players[id].PlayerPosition.x - 1, Players[id].PlayerPosition.y].Enemy != null)
            yield return ('W', _tiles[Players[id].PlayerPosition.x - 1, Players[id].PlayerPosition.y].Enemy!);
        if (Players[id].PlayerPosition.x < Width - 1 && _tiles[Players[id].PlayerPosition.x + 1, Players[id].PlayerPosition.y].Enemy != null)
            yield return ('E', _tiles[Players[id].PlayerPosition.x + 1, Players[id].PlayerPosition.y].Enemy!);
        if (Players[id].PlayerPosition.y > 0 && _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y - 1].Enemy != null)
            yield return ('N', _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y - 1].Enemy!);
        if (Players[id].PlayerPosition.y < Height - 1 && _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y + 1].Enemy != null)
            yield return ('S', _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y + 1].Enemy!);
    }

    public void RemoveEnemy(int id, IEnemy enemy)
    {
        if (Players[id].PlayerPosition.x > 0 && _tiles[Players[id].PlayerPosition.x - 1, Players[id].PlayerPosition.y].Enemy == enemy)
            _tiles[Players[id].PlayerPosition.x - 1, Players[id].PlayerPosition.y].RemoveEnemy();
        if (Players[id].PlayerPosition.x < Width - 1 && _tiles[Players[id].PlayerPosition.x + 1, Players[id].PlayerPosition.y].Enemy == enemy)
            _tiles[Players[id].PlayerPosition.x + 1, Players[id].PlayerPosition.y].RemoveEnemy();
        if (Players[id].PlayerPosition.y > 0 && _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y - 1].Enemy == enemy)
            _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y - 1].RemoveEnemy();
        if (Players[id].PlayerPosition.y < Height - 1 && _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y + 1].Enemy == enemy)
            _tiles[Players[id].PlayerPosition.x, Players[id].PlayerPosition.y + 1].RemoveEnemy();
    }

    public (int x, int y) GetRandomPassableTile()
    {
        (int x, int y) pos;
        do
        {
            pos.x = Random.Shared.Next(Width);
            pos.y = Random.Shared.Next(Height);
        } while (!_tiles[pos.x, pos.y].IsNotPassable);
        return pos;
    }
}