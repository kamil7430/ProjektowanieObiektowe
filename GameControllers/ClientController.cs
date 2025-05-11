using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.GameControllers;

public class ClientController
{
    private int _port;
    private IPAddress _ipAddress;
    private IPEndPoint _ipEndPoint;
    private CancellationToken _token;

    public ClientController(IPAddress ipAddress, int port)
    {
        _port = port;
        _ipAddress = ipAddress;
        _ipEndPoint = new(ipAddress, port);
    }

    public async Task Run()
    {
        using TcpClient client = new();
        await client.ConnectAsync(_ipEndPoint, _token);
        await using NetworkStream stream = client.GetStream();

        while (true)
        {
            var request = new ClientRequest(ClientRequestType.GameStatus);
            await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(request), _token);
            var buffer = new byte[1_024_000];
            int bytesRead = await stream.ReadAsync(buffer, _token);
            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine(json);
            GameModel.GetInstance().Deserialize(json);
            GameView.GetInstance().DrawGame(GameModel.GetInstance().Room, new Player(new ObsoleteGameController()));
            Thread.Sleep(1000);
        }
    }
}
