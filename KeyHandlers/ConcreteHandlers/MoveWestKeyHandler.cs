using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class MoveWestKeyHandler : BaseKeyHandler
{
    public MoveWestKeyHandler(IKeyHandler next, GameView drawer, int id, Room room, KeyMappings keyMappings) 
        : base(next, drawer, id, room)
    {
        _consoleKey = keyMappings.MoveWestKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (_room.PlayerMove(_id, ConsoleKey.A))
                GameModel.GetInstance().IncreaseTurn();
            else
                _drawer.UpdateMessage("You can't make that move!");
        }
        else
            _next.Handle(consoleKeyInfo);
    }
}
