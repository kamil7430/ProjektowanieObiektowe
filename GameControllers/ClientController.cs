using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;
using ProjektowanieObiektowe.TcpRequests.ReplyStructs;

namespace ProjektowanieObiektowe.GameControllers;

public class ClientController
{
    private int _id;
    private int _port;
    private IPAddress _ipAddress;
    private IPEndPoint _ipEndPoint;
    private CancellationToken _token = new();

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
        await InitializeController(stream);
        bool inGame;
        do
            inGame = await MainLoop(stream);
        while (inGame);
    }

    private async Task<bool> MainLoop(NetworkStream stream)
    {
        var request = new ClientRequest(ClientRequestType.GameStatus);
        await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(request), _token);
        var buffer = new byte[1_024_000];
        int bytesRead = await stream.ReadAsync(buffer, _token);
        string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        //Console.WriteLine(json);
        GameModel.GetInstance().Deserialize(json);
        GameView.GetInstance().DrawGame(GameModel.GetInstance().Room, _id);
        if (GameModel.GetInstance().Room.Players[_id].Stats.Health <= 0)
            return false;
        Thread.Sleep(1000);
        return true;
    }

    private async Task InitializeController(NetworkStream stream)
    {
        var request = new ClientRequest(ClientRequestType.Initial);
        await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(request), _token);
        var buffer = new byte[1_024];
        int bytesRead = await stream.ReadAsync(buffer, _token);
        string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        var reply = JsonSerializer.Deserialize<InitialRequestReply>(json);
        _id = reply.Id;
    }
}
