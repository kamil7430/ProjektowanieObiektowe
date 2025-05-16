using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class MoveNorthKeyHandler : BaseKeyHandler
{
    public MoveNorthKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings) 
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.MoveNorthKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (GameModel.GetInstance().Room.PlayerMove(_id, ConsoleKey.W))
                return new(ClientRequestType.MoveNorth);
            _drawer.UpdateMessage("You can't make that move!");
            return null;
        }
        return _next.Handle(consoleKeyInfo);
    }
}
