using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class ExitKeyHandler : BaseKeyHandler
{
    public ExitKeyHandler(IKeyHandler next, GameView drawer, int id, Room room, KeyMappings keyMappings) 
        : base(next, drawer, id, room)
    {
        _consoleKey = keyMappings.ExitKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            _player.Stats = new PlayerStats() { Health = -1 };
        else
            _next.Handle(consoleKeyInfo);
    }
}
