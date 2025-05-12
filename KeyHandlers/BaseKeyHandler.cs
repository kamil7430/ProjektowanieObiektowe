using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.KeyHandlers;

public abstract class BaseKeyHandler : IKeyHandler
{
    protected IKeyHandler _next;
    protected GameView _drawer;
    protected int _id;
    protected Player _player;
    protected Room _room;
    protected ConsoleKey _consoleKey;

    protected BaseKeyHandler(IKeyHandler next, GameView drawer, int id, Room room)
    {
        _next = next;
        _drawer = drawer;
        _id = id;
        _player = GameModel.GetInstance().Room.Players[_id];
        _room = room;
    }

    public abstract ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo);

    protected ConsoleKey ReadKey(string message)
    {
        _drawer.UpdateMessage(message);
        _drawer.DrawGame(_id);
        return Console.ReadKey(true).Key;
    }
}
