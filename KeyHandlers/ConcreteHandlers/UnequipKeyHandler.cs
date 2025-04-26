using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class UnequipKeyHandler : BaseKeyHandler
{
    public UnequipKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.UnequipKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            UnequipItem();
        else
            _next.Handle(consoleKeyInfo);
    }

    private void UnequipItem()
    {
        if (_player.LeftHand == null && _player.RightHand == null)
        {
            _drawer.UpdateMessage("There is nothing to unequip!");
            return;
        }
        if (_player.TryUnequip())
        {
            _drawer.UpdateMessage("Two-handed item unequipped!");
            return;
        }
        ConsoleKey key = ReadKey($"Choose which hand you want to\nunequip: l - left or r - right.");
        if (_player.TryUnequip(key))
            _drawer.UpdateMessage("Item unequipped!");
        else
            _drawer.UpdateMessage("There was nothing to unequip.");
    }
}
