using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class ExitKeyHandler : BaseKeyHandler
{
    public ExitKeyHandler(IKeyHandler next, GameView drawer, int id, Room room, KeyMappings keyMappings) 
        : base(next, drawer, id, room)
    {
        _consoleKey = keyMappings.ExitKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            _player.Stats = new PlayerStats() { Health = -1 };
            return null;
        }
        return _next.Handle(consoleKeyInfo);
    }
}
