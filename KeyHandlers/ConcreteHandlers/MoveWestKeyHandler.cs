using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class MoveWestKeyHandler : BaseKeyHandler
{
    public MoveWestKeyHandler(IKeyHandler next, Drawer drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.MoveWestKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (_room.PlayerMove(ConsoleKey.A))
                GameController.IncreaseTurn();
            else
                _drawer.UpdateMessage("You can't make that move!");
        }
        else
            _next.Handle(consoleKeyInfo);
    }
}
