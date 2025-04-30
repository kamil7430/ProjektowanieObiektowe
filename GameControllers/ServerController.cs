using ProjektowanieObiektowe.GameModels;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ProjektowanieObiektowe.GameControllers;

public class ServerController : IDisposable
{
    private const int MAX_PLAYERS = 9;
    private int _port;
    private IPEndPoint _ipEndPoint;
    private ConcurrentDictionary<int, TcpClient> _clients = [];
    private int _nextId = 0;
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
        Console.WriteLine(_model.Serialize());
        Environment.Exit(-1);
        Task.Run(() => AcceptPlayers(_cancellationToken));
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
                await AddClient(handler);
            }
            catch (OperationCanceledException) { }
        }
        listener.Stop();
    }

    private async Task AddClient(TcpClient client)
    {
        lock (_clientsDictionarySyncPrimitive)
        {
            if (_clients.Count > MAX_PLAYERS)
            {
                client.Close();
                return;
            }
            _clients[_nextId++] = client;
        }
        //var msg = $"Jesteœ moim numerem {_clients.Count - 1}!";
        //await using NetworkStream stream = client.GetStream();
        //var bytes = Encoding.UTF8.GetBytes(msg);
        //await stream.WriteAsync(bytes);
    }

    private async Task ServeClient(int id)
    {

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