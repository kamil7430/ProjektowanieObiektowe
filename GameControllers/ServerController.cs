using ProjektowanieObiektowe.GameModels;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProjektowanieObiektowe.GameControllers.RequestHandlers;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.GameControllers;

public class ServerController : IDisposable
{
    public const int MAX_PLAYERS = 9;
    private int _port;
    private IPEndPoint _ipEndPoint;
    private TcpClient?[] _clients = new TcpClient[MAX_PLAYERS];
    private int _clientsCount = 0;
    private Lock _clientsArrayLock = new();
    private CancellationToken _cancellationToken = new();
    protected bool _disposed = false;

    public ServerController(int port)
    {
        _port = port;
        _ipEndPoint = new(IPAddress.Any, port);
    }

    public void Run()
    {
        Task.Run(() => AcceptPlayers(_cancellationToken), _cancellationToken);
        while (true)
        {
            PrintServerStatus();
            Thread.Sleep(1000);
        }
    }

    private void PrintServerStatus()
    {
        Console.Clear();
        Console.WriteLine($"Players on server: {_clientsCount}\nPlayer list:");
        for (int i = 0; i < MAX_PLAYERS; i++)
            Console.WriteLine($"[{i + 1}] {_clients[i]?.ToString() ?? "Free"}");
        Console.WriteLine($"Turn: {GameModel.GetInstance().Turn}");
        Console.WriteLine($"Now moves: {GameModel.GetInstance().CurrentTurnPlayerId}");
    }

    private async Task AcceptPlayers(CancellationToken token)
    {
        TcpListener listener = new(_ipEndPoint);
        while (!token.IsCancellationRequested)
        {
            listener.Start();
            try
            {
                TcpClient handler = await listener.AcceptTcpClientAsync(token);
                AddClient(handler);
            }
            catch (OperationCanceledException) { }
        }
        listener.Stop();
    }

    private void AddClient(TcpClient client)
    {
        lock (_clientsArrayLock)
        {
            int index = GetFreeIndexInClientsArray();
            if (index == -1)
            {
                client.Close();
                return;
            }
            _clients[index] = client;
            _clientsCount++;
            Task.Run(() => ServeClient(index, _cancellationToken), _cancellationToken);
        }
    }

    private async Task ServeClient(int id, CancellationToken token)
    {
        try
        {
            GameModel.GetInstance().JoinGame(id);
            var client = _clients[id];
            await using NetworkStream stream = client.GetStream();
            var buffer = new byte[10_240];
            while (!token.IsCancellationRequested && client.Connected)
            {
                int received = await stream.ReadAsync(buffer, token);
                string json = Encoding.UTF8.GetString(buffer, 0, received);
                var request = JsonSerializer.Deserialize<ClientRequest>(json);
                await request.Handle(id, stream, token);
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (JsonException) { }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Environment.Exit(-1);
        }
        RemoveClient(id);
    }

    private void RemoveClient(int id)
    {
        try
        {
            GameModel.GetInstance().QuitGame(id);
            lock (_clientsArrayLock)
            {
                _clientsCount--;
                _clients[id]?.Close();
                _clients[id] = null;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Environment.Exit(-1);
        }
    }

    private int GetFreeIndexInClientsArray()
    {
        lock (_clientsArrayLock)
        {
            if (_clientsCount == MAX_PLAYERS)
                return -1;
            for (int i = 0; i < MAX_PLAYERS; i++)
                if (_clients[i] == null)
                    return i;
        }
        throw new Exception("_clientCount does not match actual client count!");
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                lock (_clientsArrayLock)
                {
                    foreach (var client in _clients)
                        client?.Close();
                }
            }
            _disposed = true;
        }
    }

    ~ServerController() => Dispose(false);
}