using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers;

public interface IKeyHandler
{
    public ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo);
}
