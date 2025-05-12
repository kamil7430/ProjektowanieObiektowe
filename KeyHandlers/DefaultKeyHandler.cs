using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers;

public class DefaultKeyHandler : IKeyHandler
{
    public ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        var drawer = GameView.GetInstance();
        drawer.UpdateMessage($"Key {consoleKeyInfo.KeyChar} is not valid.");
        return null;
    }
}
