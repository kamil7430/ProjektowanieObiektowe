namespace ProjektowanieObiektowe.TcpRequests;

public enum ClientRequestType
{
    Initial,
    GameStatus,
    MoveEast,
    MoveNorth,
    MoveSouth,
    MoveWest,
    DrinkElixir,
    DropAll,
    DropItem,
    EquipItem,
    PickUpItem,
    UnequipItem,
    Attack
}