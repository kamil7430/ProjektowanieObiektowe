using ProjektowanieObiektowe.Items;

namespace ProjektowanieObiektowe;

public class GameController
{
    private readonly Room _room = new();
    private readonly Player _player = new();

    public void Run()
    {
        char key;
        do
        {
            Drawer.Draw(_room, _player);
            key = Console.ReadKey(true).KeyChar;
            switch (key)
            {
                case 'w': case 'a': case 's': case 'd':
                    if(!_room.PlayerMove(key))
                        Drawer.UpdateMessage("You can't make that move!");
                    break;
                case 'e':
                    PickUpItem();
                    break;
                case 'q':
                    DropItem();
                    break;
                case 'h':
                    EquipItem();
                    break;
                case 'j':
                    UnequipItem();
                    break;
            }
        } while (key != '`');
    }

    private void PickUpItem()
    {
        if (!_room.IsPlayerNearItems())
        {
            Drawer.UpdateMessage("There is nothing to pick up!");
            return;
        }
        Drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to pick up.");
        Drawer.Draw(_room, _player);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            var items = _room.GetItemsNearPlayer().ToList();
            if (items.Count <= choice)
            {
                Drawer.UpdateMessage($"There is no item at index {choice}!");
                return;
            }
            var item = items[choice];
            _room.RemoveItemFromFloor(item);
            _player.AddToInventory(item);
            Drawer.UpdateMessage($"Picked up {item.ToString()}");
        }
        catch (FormatException)
        {
            Drawer.UpdateMessage("This is not a valid digit.");
        }
    }

    private void DropItem()
    {
        if (_player.Items.Count == 0)
        {
            Drawer.UpdateMessage("There is nothing to drop!");
            return;
        }
        Drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to drop.");
        Drawer.Draw(_room, _player);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if(_player.Items.Count <= choice)
            {
                Drawer.UpdateMessage($"There is no item at index {choice}!");
                return;
            }
            var item = _player.Items[choice];
            _player.RemoveFromInventory(item);
            _room.PutItemOnFloor(item);
            Drawer.UpdateMessage($"Dropped item {item.ToString()}");
        }
        catch (FormatException)
        {
            Drawer.UpdateMessage("This is not a valid digit.");
        }
    }

    private void EquipItem()
    {
        if (!_player.IsEquippableItemInInventory())
        {
            Drawer.UpdateMessage("There is nothing to equip!");
            return;
        }
        Drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to equip.");
        Drawer.Draw(_room, _player);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if (_player.Items.Count <= choice)
            {
                Drawer.UpdateMessage($"There is no item at index {choice}!");
                return;
            }
            if (_player.TryEquip(choice, this))
                Drawer.UpdateMessage("Item equipped!");
            else
                Drawer.UpdateMessage("This item is not Equippable.");
        }
        catch (FormatException)
        {
            Drawer.UpdateMessage("This is not a valid input.");
        }
    }

    public char ReadKey(string message)
    {
        Drawer.UpdateMessage(message);
        Drawer.Draw(_room, _player);
        return Console.ReadKey(true).KeyChar;
    }

    private void UnequipItem()
    {
        if (_player.LeftHand == null && _player.RightHand == null)
        {
            Drawer.UpdateMessage("There is nothing to unequip!");
            return;
        }
        if (_player.TryUnequip())
        {
            Drawer.UpdateMessage("Two-handed item unequipped!");
            return;
        }
        char key = ReadKey($"Choose which hand you want to\nunequip: l - left or r - right.");
        if (_player.TryUnequip(key))
            Drawer.UpdateMessage("Item unequipped!");
        else
            Drawer.UpdateMessage("There was nothing to unequip.");
    }
}