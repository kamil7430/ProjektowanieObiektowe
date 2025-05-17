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
    private const int MAX_PLAYERS = 9;
    private int _port;
    private IPEndPoint _ipEndPoint;
    private ConcurrentDictionary<int, TcpClient> _clients = [];
    private int _clientsCount = 0;
    private int _nextId = -1;
    private Lock _clientsDictionaryLock = new();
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
        foreach (var pair in _clients)
            Console.WriteLine($"[{pair.Key}] {pair.Value}");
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
        lock (_clientsDictionaryLock)
        {
            if (_clientsCount > MAX_PLAYERS)
            {
                client.Close();
                return;
            }
            _clients[++_nextId] = client;
            _clientsCount++;
            Task.Run(() => ServeClient(_nextId, _cancellationToken), _cancellationToken);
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
            lock (_clientsDictionaryLock)
            {
                _clientsCount--;
                if (!_clients.Remove(id, out var client))
                    return;
                client.Close();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Environment.Exit(-1);
        }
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
                lock (_clientsDictionaryLock)
                {
                    foreach (var client in _clients)
                        client.Value.Close();
                }
            }
            _disposed = true;
        }
    }

    ~ServerController() => Dispose(false);
}