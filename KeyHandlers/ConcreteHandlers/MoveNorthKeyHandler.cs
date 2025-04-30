using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class MoveNorthKeyHandler : BaseKeyHandler
{
    public MoveNorthKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.MoveNorthKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (_room.PlayerMove(ConsoleKey.W))
                GameModel.GetInstance().IncreaseTurn();
            else
                _drawer.UpdateMessage("You can't make that move!");
        }
        else
            _next.Handle(consoleKeyInfo);
    }
}
