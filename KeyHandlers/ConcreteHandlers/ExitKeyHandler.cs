using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class ExitKeyHandler : BaseKeyHandler
{
    public event EventHandler? PlayerExited;

    public ExitKeyHandler(IKeyHandler next, Drawer drawer, Player player, Room room, ConsoleKey consoleKey = ConsoleKey.Oem3) : base(next, drawer, player, room, consoleKey) { }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            OnPlayerExited(EventArgs.Empty);
        else
            _next.Handle(consoleKeyInfo);
    }

    private void OnPlayerExited(EventArgs e)
        => PlayerExited?.Invoke(this, e);
}
