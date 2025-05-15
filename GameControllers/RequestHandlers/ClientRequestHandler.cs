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
                await HandleGameStatusRequest(stream, token);
                break;
            case ClientRequestType.Initial:
                await HandleInitialRequest(id, stream, token);
                break;
            case ClientRequestType.MoveEast:
                HandleMoveRequest(id, ConsoleKey.D);
                break;
            case ClientRequestType.MoveNorth:
                HandleMoveRequest(id, ConsoleKey.W);
                break;
            case ClientRequestType.MoveSouth:
                HandleMoveRequest(id, ConsoleKey.S);
                break;
            case ClientRequestType.MoveWest:
                HandleMoveRequest(id, ConsoleKey.A);
                break;
            case ClientRequestType.DrinkElixir:
                HandleDrinkElixirRequest(id, request);
                break;
            case ClientRequestType.DropAll:
                HandleDropAllRequest(id);
                break;
            case ClientRequestType.DropItem:
                HandleDropItemRequest(id, request);
                break;
            case ClientRequestType.EquipItem:
                HandleEquipItemRequest(id, request);
                break;
            case ClientRequestType.PickUpItem:
                HandlePickUpItemRequest(id, request);
                break;
            case ClientRequestType.UnequipItem:
                HandleUnequipItemRequest(id, request);
                break;
            case ClientRequestType.Attack:
                HandleAttackRequest(id, request);
                break;
            default:
                throw new NotSupportedException();
        }
    }

    private static async Task HandleGameStatusRequest(NetworkStream stream, CancellationToken token)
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

    private static void HandleMoveRequest(int id, ConsoleKey direction)
        => GameModel.GetInstance().Move(id, direction);

    private static void HandleDrinkElixirRequest(int id, ClientRequest request)
        => GameModel.GetInstance().Drink(id, (int)request.Arguments[0]);

    private static void HandleDropAllRequest(int id)
        => GameModel.GetInstance().DropAll(id);

    private static void HandleDropItemRequest(int id, ClientRequest request)
        => GameModel.GetInstance().DropItem(id, (int)request.Arguments[0]);

    private static void HandleEquipItemRequest(int id, ClientRequest request)
        => GameModel.GetInstance().EquipItem(id, 
            (int)request.Arguments[0], (ConsoleKey)request.Arguments[1]);

    private static void HandlePickUpItemRequest(int id, ClientRequest request)
        => GameModel.GetInstance().PickUpItem(id, (int)request.Arguments[0]);

    private static void HandleUnequipItemRequest(int id, ClientRequest request)
        => GameModel.GetInstance().UnequipItem(id, (ConsoleKey)request.Arguments[0]);

    private static void HandleAttackRequest(int id, ClientRequest request)
        => GameModel.GetInstance().Attack(id, (char)request.Arguments[0],
            (int)request.Arguments[1], (int)request.Arguments[2]);
}