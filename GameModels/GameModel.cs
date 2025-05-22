using ProjektowanieObiektowe.GameModels.Subjects;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    [JsonInclude]
    public int Turn { get; private set; }
    [JsonInclude]
    public Room Room { get; private set; }
    [JsonInclude]
    public int CurrentTurnPlayerId { get; private set; }
    [JsonInclude]
    public TurnSubject TurnSubject { get; private set; }
    [JsonIgnore]
    private static GameModel? _instance = null;

    public static GameModel GetInstance()
    {
        _instance ??= new();
        return _instance;
    }

    [JsonConstructor]
    private GameModel(int Turn, Room Room, int CurrentTurnPlayerId, TurnSubject TurnSubject)
    {
        this.Turn = Turn;
        this.Room = Room;
        this.CurrentTurnPlayerId = CurrentTurnPlayerId;
        this.TurnSubject = TurnSubject;
        _instance = this;
    }

    private GameModel()
    {
        TurnSubject = new();
        Room = Director.Construct(new MapBuilder());
        CurrentTurnPlayerId = -1;
        foreach (var entity in Room.GetEnemiesPositions().Keys)
            TurnSubject.AttachNonserializable(entity.Behaviour);
    }

    public void IncreaseTurn()
    {
        Turn++;
        SetNextPlayerTurn();
        TurnSubject.Notify(Turn);
    }

    private void SetNextPlayerTurn()
    {
        foreach (var key in Room.GetPlayersIndexes())
        {
            if (key > CurrentTurnPlayerId)
            {
                CurrentTurnPlayerId = key;
                return;
            }
        }
        CurrentTurnPlayerId = Room.GetPlayersIndexes().First();
    }
}
