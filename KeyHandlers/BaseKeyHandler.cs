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
    protected ConsoleKey _consoleKey;

    protected BaseKeyHandler(IKeyHandler next, GameView drawer, int id)
    {
        _next = next;
        _drawer = drawer;
        _id = id;
    }

    public abstract ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo);

    protected ConsoleKey ReadKey(string message)
    {
        _drawer.UpdateMessage(message);
        _drawer.DrawGame(_id);
        return Console.ReadKey(true).Key;
    }
}
