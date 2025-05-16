using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DropAllKeyHandler : BaseKeyHandler
{
    public DropAllKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings) 
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.DropAllKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (GameModel.GetInstance().Room.Players[_id].Items.Count == 0)
            {
                _drawer.UpdateMessage("There is nothing to drop!");
                return null;
            }
            return new ClientRequest(ClientRequestType.DropAll);
        }
        return _next.Handle(consoleKeyInfo);
    }
}