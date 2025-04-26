using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DropKeyHandler : BaseKeyHandler
{
    public DropKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings)
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.DropKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            DropItem();
        else
            _next.Handle(consoleKeyInfo);
    }

    private void DropItem()
    {
        if (_player.Items.Count == 0)
        {
            _drawer.UpdateMessage("There is nothing to drop!");
            return;
        }
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to drop.");
        _drawer.DrawGame(_room, _player);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if (_player.Items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return;
            }
            var item = _player.Items[choice];
            _player.RemoveFromInventory(item);
            _room.PutItemOnFloor(item);
            _drawer.UpdateMessage($"Dropped item {item.ToString()}");
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid digit.");
        }
    }
}
