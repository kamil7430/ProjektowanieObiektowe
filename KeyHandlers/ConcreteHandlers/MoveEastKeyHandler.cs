using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class MoveEastKeyHandler : BaseKeyHandler
{
    public MoveEastKeyHandler(IKeyHandler next, Drawer drawer, Player player, Room room, ConsoleKey consoleKey = ConsoleKey.D) : base(next, drawer, player, room, consoleKey) { }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (!_room.PlayerMove(ConsoleKey.D))
                _drawer.UpdateMessage("You can't make that move!");
        }
        else
            _next.Handle(consoleKeyInfo);
    }
}
