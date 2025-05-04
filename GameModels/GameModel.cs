using ProjektowanieObiektowe.GameModels.Subjects;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    [JsonInclude]
    public int Turn { get; private set; } = 0;
    [JsonInclude]
    public Room Room { get; private set; }
    [JsonInclude]
    private List<Player> _players;
    [JsonInclude]
    public TurnSubject TurnSubject { get; private set; }
    [JsonIgnore]
    private static GameModel? _instance = null;

    public static GameModel GetInstance()
    {
        _instance ??= new();
        return _instance;
    }

    private GameModel()
    {
        Room = Director.Construct(new MapBuilder());
        _players = new();
        TurnSubject = new();
    }

    public void IncreaseTurn()
    {
        Turn++;
        TurnSubject.Notify(Turn);
    }
}
