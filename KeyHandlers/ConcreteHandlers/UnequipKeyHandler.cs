using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class UnequipKeyHandler : BaseKeyHandler
{
    public UnequipKeyHandler(IKeyHandler next, GameView drawer, int id, Room room, KeyMappings keyMappings) 
        : base(next, drawer, id, room)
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
        if (_player.LeftHand == null && _player.RightHand == null)
        {
            _drawer.UpdateMessage("There is nothing to unequip!");
            return null;
        }
        if (_player.TryUnequip())
        {
            _drawer.UpdateMessage("Two-handed item unequipped!");
            return null;
        }
        ConsoleKey key = ReadKey($"Choose which hand you want to\nunequip: l - left or r - right.");
        if (_player.TryUnequip(key))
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
