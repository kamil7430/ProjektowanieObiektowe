using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DrinkElixirKeyHandler : BaseKeyHandler
{
    public DrinkElixirKeyHandler(IKeyHandler next, GameView drawer, int id, Room room, KeyMappings keyMappings) 
        : base(next, drawer, id, room)
    {
        _consoleKey = keyMappings.DrinkElixirKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            return DrinkElixir();
        return _next.Handle(consoleKeyInfo);
    }
    
    private ClientRequest? DrinkElixir()
    {
        _room = GameModel.GetInstance().Room;
        _player = _room.Players[_id];
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to drink.");
        _drawer.DrawGame(_id);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if (_player.Items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return null;
            }
            var item = _player.Items[choice];
            if (!item.IsElixir())
            {
                _drawer.UpdateMessage("This item is not an elixir.");
                return null;
            }
            _drawer.UpdateMessage($"You drank {item.ToString()}.");
            return new ClientRequest()
            {
                Type = ClientRequestType.DrinkElixir,
                Arguments = [choice],
            };
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid input.");
        }
        return null;
    }
}