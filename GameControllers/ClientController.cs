using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameControllers;

public class ClientController : IGameController
{
    private int _port;
    private IPAddress _ipAddress;
    private IPEndPoint _ipEndPoint;

    public ClientController(IPAddress ipAddress, int port)
    {
        _port = port;
        _ipAddress = ipAddress;
        _ipEndPoint = new(ipAddress, port);
    }

    public void Run()
    {
        throw new NotImplementedException();
    }
}
