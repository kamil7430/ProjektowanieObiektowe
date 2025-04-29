using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ProjektowanieObiektowe.GameControllers;

public class ServerController : IGameController, IDisposable
{
    private int MAX_PLAYERS = 9;
    private int _port;
    private IPEndPoint _ipEndPoint;
    private ConcurrentDictionary<int, TcpClient> _clients = [];
    private object _clientsDictionarySyncPrimitive = new();
    private CancellationToken _cancellationToken = new();
    protected bool _disposed = false;

    public ServerController(int port)
    {
        _port = port;
        _ipEndPoint = new(IPAddress.Any, port);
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
                lock (_clientsDictionarySyncPrimitive)
                {
                    if (_clients.Count > MAX_PLAYERS)
                    {
                        handler.Close();
                        continue;
                    }
                    _clients[_clients.Count] = handler;
                }
                await WelcomePlayer(handler);
            }
            catch (OperationCanceledException) { }
        }
        listener.Stop();
    }

    private async Task WelcomePlayer(TcpClient client)
    {
        var msg = $"Jesteœ moim numerem {_clients.Count - 1}!";
        await using NetworkStream stream = client.GetStream();
        var bytes = Encoding.UTF8.GetBytes(msg);
        await stream.WriteAsync(bytes);
    }

    public void Run()
    {
        Task.Run(() => AcceptPlayers(_cancellationToken));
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