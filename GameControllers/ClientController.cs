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
        var jsonSizeBuffer = new byte[sizeof(int)];
        int sumOfBytes = 0;
        while (sumOfBytes < sizeof(int))
            sumOfBytes = await stream.ReadAsync(jsonSizeBuffer, sumOfBytes, sizeof(int) - sumOfBytes, _token);
        int jsonSize = BitConverter.ToInt32(jsonSizeBuffer);
        var buffer = new byte[jsonSize];
        sumOfBytes = 0;
        while (sumOfBytes < jsonSize)
            sumOfBytes = await stream.ReadAsync(buffer, sumOfBytes, jsonSize - sumOfBytes, _token);
        GameModel.GetInstance().Deserialize(buffer);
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
        GameView.GetInstance().DrawGame(_id);
        ClientRequest? request = null;
        while (Console.KeyAvailable)
            Console.ReadKey(true);
        while (request == null)
        {
            GameView.GetInstance().ClearMessages();
            request = _handlerChain!.Handle(Console.ReadKey(true));
            GameView.GetInstance().DrawGame(_id);
        }
        await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(request), _token);
    }
}
