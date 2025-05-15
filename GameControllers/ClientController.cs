using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.KeyHandlers;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;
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
    private IKeyHandler? _handlerChain = null;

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
        var buffer = new byte[64_000];
        int bytesRead = await stream.ReadAsync(buffer, _token);
        int jsonSize = JsonSerializer.Deserialize<int>(Encoding.UTF8.GetString(buffer, 0, bytesRead));
        StringBuilder jsonBuilder = new();
        int sumOfBytes = 0;
        while (sumOfBytes < jsonSize)
        {
            bytesRead = await stream.ReadAsync(buffer, _token);
            jsonBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
            sumOfBytes += bytesRead;
        }
        string json = jsonBuilder.ToString();
        GameModel.GetInstance().Deserialize(json);
        _handlerChain ??= Director.Construct(new KeyHandlersBuilder(
            GameView.GetInstance(), _id, GameModel.GetInstance().Room));
        GameView.GetInstance().DrawGame(_id);
        if (GameModel.GetInstance().Room.Players[_id].Stats.Health <= 0)
        {
            GameView.GetInstance().UpdateMessage("You died!");
            GameView.GetInstance().DrawGame(_id);
            return false;
        }
        if (GameModel.GetInstance().CurrentTurnPlayerId == _id)
            await PerformMove(stream);
        Thread.Sleep(250);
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
        _id = reply?.Id ?? throw new IOException();
    }

    private async Task PerformMove(NetworkStream stream)
    {
        GameView.GetInstance().UpdateMessage("Now it's your turn!");
        GameView.GetInstance().DrawGame(_id);
        ClientRequest? request = null;
        while (Console.KeyAvailable)
            Console.ReadKey(true);
        while (request == null)
        {
            request = _handlerChain.Handle(Console.ReadKey(true));
            GameView.GetInstance().DrawGame(_id);
            GameView.GetInstance().ClearMessages();
        }
        await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(request), _token);
    }
}
