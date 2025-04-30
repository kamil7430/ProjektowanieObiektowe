using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameControllers;

public class ClientController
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

    public async Task Run()
    {
        using TcpClient client = new();
        await client.ConnectAsync(_ipEndPoint);
        await using NetworkStream stream = client.GetStream();

        var buffer = new byte[1024];
        int received = await stream.ReadAsync(buffer);
        Console.WriteLine(Encoding.UTF8.GetString(buffer));
    }
}
