namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DropAllKeyHandler : BaseKeyHandler
{
    public DropAllKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.DropAllKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            if (_player.Items.Count == 0)
            {
                _drawer.UpdateMessage("There is nothing to drop!");
                return;
            }
            int count = 0;
            while (_player.Items.Count > 0)
            {
                var item = _player.Items[0];
                _player.RemoveFromInventory(item);
                _room.PutItemOnFloor(item);
                count++;
            }
            _drawer.UpdateMessage($"Dropped {count} items.");
        }
        else
            _next.Handle(consoleKeyInfo);
    }
}