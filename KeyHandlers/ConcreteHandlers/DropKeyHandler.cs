using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DropKeyHandler : BaseKeyHandler
{
    public DropKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings)
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.DropKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            return DropItem();
        return _next.Handle(consoleKeyInfo);
    }

    private ClientRequest? DropItem()
    {
        Player player = GameModel.GetInstance().Room.Players[_id];
        if (player.Items.Count == 0)
        {
            _drawer.UpdateMessage("There is nothing to drop!");
            return null;
        }
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to drop.");
        _drawer.DrawGame(_id);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if (player.Items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return null;
            }
            _drawer.UpdateMessage($"Dropped item {player.Items[choice].ToString()}");
            return new ClientRequest()
            {
                Type = ClientRequestType.DropItem,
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
