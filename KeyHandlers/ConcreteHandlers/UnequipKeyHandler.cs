using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class UnequipKeyHandler : BaseKeyHandler
{
    public UnequipKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings) 
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.UnequipKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            return UnequipItem();
        return _next.Handle(consoleKeyInfo);
    }

    private ClientRequest? UnequipItem()
    {
        Player player = GameModel.GetInstance().Room.Players[_id];
        if (player.LeftHand == null && player.RightHand == null)
        {
            _drawer.UpdateMessage("There is nothing to unequip!");
            return null;
        }
        if (player.TryUnequip())
        {
            _drawer.UpdateMessage("Two-handed item unequipped!");
            return new ClientRequest()
            {
                Type = ClientRequestType.UnequipItem,
                Arguments = [(int)ConsoleKey.B]
            };
        }
        ConsoleKey key = ReadKey($"Choose which hand you want to\nunequip: l - left or r - right.");
        if (player.TryUnequip(key))
        {
            _drawer.UpdateMessage("Item unequipped!");
            return new ClientRequest()
            {
                Type = ClientRequestType.UnequipItem,
                Arguments = [(int)key]
            };
        }
        _drawer.UpdateMessage("There was nothing to unequip.");
        return null;
    }
}
