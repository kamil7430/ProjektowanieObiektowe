using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers;

public interface IKeyHandler
{
    public void Handle(ConsoleKeyInfo consoleKeyInfo);
}
