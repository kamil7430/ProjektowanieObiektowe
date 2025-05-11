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
    private int _nextId = -1;
    private object _clientsDictionarySyncPrimitive = new();
    private CancellationToken _cancellationToken = new();
    protected bool _disposed = false;
    private GameModel _model = GameModel.GetInstance();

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
            Console.WriteLine($"Mam {_clients.Count} graczy.");
            Thread.Sleep(5000);
        }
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
        lock (_clientsDictionarySyncPrimitive)
        {
            if (_clients.Count > MAX_PLAYERS)
            {
                client.Close();
                return;
            }
            _clients[++_nextId] = client;
            Task.Run(() => ServeClient(_nextId, _cancellationToken), _cancellationToken);
        }
    }

    private async Task ServeClient(int id, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && _clients.TryGetValue(id, out var client))
            {
                await using NetworkStream stream = client.GetStream();
                var buffer = new byte[10_240];
                while (!token.IsCancellationRequested && client.Connected)
                {
                    int received = await stream.ReadAsync(buffer, token);
                    string json = Encoding.UTF8.GetString(buffer, 0, received);
                    Console.WriteLine(json);
                    var request = JsonSerializer.Deserialize<ClientRequest>(json);
                    await request.Handle(stream, token);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        Console.WriteLine("wychodze");
        RemoveClient(id);
    }

    private void RemoveClient(int id)
    {
        lock (_clientsDictionarySyncPrimitive)
        {
            if (!_clients.Remove(id, out var client))
                return;
            if (client.Connected)
                client.Close();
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
                lock (_clientsDictionarySyncPrimitive)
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