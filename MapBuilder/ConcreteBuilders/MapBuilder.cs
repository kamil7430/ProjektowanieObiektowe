namespace ProjektowanieObiektowe.MapBuilder.ConcreteBuilders;

public class MapBuilder : IBuilder
{
    private readonly Tile[,] _tiles = new Tile[Room.WIDTH, Room.HEIGHT];
    
    public void BuildEmptyDungeon()
    {
        for (int i = 0; i < Room.HEIGHT; i++)
            for (int j = 0; j < Room.WIDTH; j++)
                _tiles[i, j] = new(false);
    }

    public void BuildFilledDungeon()
    {
        for (int i = 0; i < Room.HEIGHT; i++)
            for (int j = 0; j < Room.WIDTH; j++)
                _tiles[i, j] = new(true);
    }

    public void AddPaths()
    {
        throw new NotImplementedException();
    }

    public void AddChambers()
    {
        throw new NotImplementedException();
    }

    public void AddMainChamber()
    {
        throw new NotImplementedException();
    }

    public void AddItems()
    {
        throw new NotImplementedException();
    }

    public void AddWeapons()
    {
        throw new NotImplementedException();
    }

    public void AddModifiedWeapons()
    {
        throw new NotImplementedException();
    }

    public void AddElixirs()
    {
        throw new NotImplementedException();
    }

    public void AddEnemies()
    {
        throw new NotImplementedException();
    }

    public object GetResult() => new Room(_tiles);
}