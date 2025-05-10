using System.Net.Sockets;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.GameControllers.RequestHandlers;

public static class ClientRequestHandler
{
    public static async Task Handle(this ClientRequest request, NetworkStream stream, CancellationToken token)
    {
        switch (request.Type)
        {
            case ClientRequestType.GameStatus:
                await HandleGameStatus(request, stream, token);
                break;
            default:
                throw new NotSupportedException();
        }
    }

    private static async Task HandleGameStatus(ClientRequest request, NetworkStream stream, CancellationToken token)
    {
        var model = GameModel.GetInstance().Serialize();
        try
        {
            await stream.WriteAsync(model, token);
        }
        catch (OperationCanceledException) { }
    }
}