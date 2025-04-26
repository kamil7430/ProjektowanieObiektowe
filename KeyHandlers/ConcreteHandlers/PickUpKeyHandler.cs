using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class PickUpKeyHandler : BaseKeyHandler
{
    public PickUpKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.PickUpKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            PickUpItem();
        else
            _next.Handle(consoleKeyInfo);
    }

    private void PickUpItem()
    {
        if (!_room.IsPlayerNearItems())
        {
            _drawer.UpdateMessage("There is nothing to pick up!");
            return;
        }
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to pick up.");
        _drawer.DrawGame(_room, _player);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            var items = _room.GetItemsNearPlayer().ToList();
            if (items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return;
            }
            var item = items[choice];
            _room.RemoveItemFromFloor(item);
            _player.AddToInventory(item);
            _drawer.UpdateMessage($"Picked up {item.ToString()}");
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid digit.");
        }
    }
}
