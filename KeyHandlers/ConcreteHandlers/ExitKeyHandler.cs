using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class ExitKeyHandler : BaseKeyHandler
{
    public ExitKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings) 
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.ExitKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            Environment.Exit(0);
        return _next.Handle(consoleKeyInfo);
    }
}
