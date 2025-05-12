using System.Net.Sockets;
using System.Text.Json;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;
using ProjektowanieObiektowe.TcpRequests.ReplyStructs;

namespace ProjektowanieObiektowe.GameControllers.RequestHandlers;

public static class ClientRequestHandler
{
    public static async Task Handle(this ClientRequest request, int id, NetworkStream stream, CancellationToken token)
    {
        switch (request.Type)
        {
            case ClientRequestType.GameStatus:
                await HandleGameStatus(stream, token);
                break;
            case ClientRequestType.Initial:
                await HandleInitialRequest(id, stream, token);
                break;
            default:
                throw new NotSupportedException();
        }
    }

    private static async Task HandleGameStatus(NetworkStream stream, CancellationToken token)
    {
        var model = GameModel.GetInstance().Serialize();
        var jsonSize = JsonSerializer.SerializeToUtf8Bytes(model.Length);
        try
        {
            await stream.WriteAsync(jsonSize, token);
            await stream.WriteAsync(model, token);
        }
        catch (OperationCanceledException) { }
    }

    private static async Task HandleInitialRequest(int id, NetworkStream stream, CancellationToken token)
    {
        InitialRequestReply reply = new(id);
        try
        {
            await stream.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(reply), token);
        }
        catch (OperationCanceledException) { }
    }
}