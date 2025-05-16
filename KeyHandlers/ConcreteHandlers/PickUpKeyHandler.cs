using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class PickUpKeyHandler : BaseKeyHandler
{
    public PickUpKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings) 
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.PickUpKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            return PickUpItem();
        return _next.Handle(consoleKeyInfo);
    }

    private ClientRequest? PickUpItem()
    {
        Room room = GameModel.GetInstance().Room;
        if (!room.IsPlayerNearItems(_id))
        {
            _drawer.UpdateMessage("There is nothing to pick up!");
            return null;
        }
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to pick up.");
        _drawer.DrawGame(_id);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            var items = room.GetItemsNearPlayer(_id).ToList();
            if (items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return null;
            }
            _drawer.UpdateMessage($"Picked up {items[choice].ToString()}");
            return new ClientRequest()
            {
                Type = ClientRequestType.PickUpItem,
                Arguments = [choice]
            };
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid digit.");
        }
        return null;
    }
}
