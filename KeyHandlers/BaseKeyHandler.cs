using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers;

public abstract class BaseKeyHandler : IKeyHandler
{
    protected IKeyHandler _next;
    protected Drawer _drawer;
    protected Player _player;
    protected Room _room;
    protected ConsoleKey _consoleKey;

    public BaseKeyHandler(IKeyHandler next, Drawer drawer, Player player, Room room, ConsoleKey consoleKey)
    {
        _next = next;
        _drawer = drawer;
        _player = player;
        _room = room;
        _consoleKey = consoleKey;
    }

    public abstract void Handle(ConsoleKeyInfo consoleKeyInfo);

    protected ConsoleKey ReadKey(string message)
    {
        _drawer.UpdateMessage(message);
        _drawer.DrawGame(_room, _player);
        return Console.ReadKey(true).Key;
    }
}
