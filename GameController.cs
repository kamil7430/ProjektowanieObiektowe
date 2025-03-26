using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

namespace ProjektowanieObiektowe;

public class GameController
{
    private readonly Room _room;
    private readonly Player _player;
    private readonly Drawer _drawer;

    public GameController()
    {
        _drawer = Drawer.GetInstance();
        _player = new();
        _room = Director.Construct(new MapBuilder());
    }
    
    public void Run()
    {
        _drawer.DrawManual();
        Console.ReadKey(true);
        char key;
        do
        {
            _drawer.DrawGame(_room, _player);
            key = Console.ReadKey(true).KeyChar;
            switch (key)
            {
                case 'w': case 'a': case 's': case 'd':
                    if(!_room.PlayerMove(key))
                        _drawer.UpdateMessage("You can't make that move!");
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
            if(_player.Items.Count <= choice)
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

    private void EquipItem()
    {
        if (!_player.IsEquippableItemInInventory())
        {
            _drawer.UpdateMessage("There is nothing to equip!");
            return;
        }
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to equip.");
        _drawer.DrawGame(_room, _player);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if (_player.Items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return;
            }
            if (_player.TryEquip(choice, this))
                _drawer.UpdateMessage("Item equipped!");
            else
                _drawer.UpdateMessage("This item is not Equippable.");
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid input.");
        }
    }

    public char ReadKey(string message)
    {
        _drawer.UpdateMessage(message);
        _drawer.DrawGame(_room, _player);
        return Console.ReadKey(true).KeyChar;
    }

    private void UnequipItem()
    {
        if (_player.LeftHand == null && _player.RightHand == null)
        {
            _drawer.UpdateMessage("There is nothing to unequip!");
            return;
        }
        if (_player.TryUnequip())
        {
            _drawer.UpdateMessage("Two-handed item unequipped!");
            return;
        }
        char key = ReadKey($"Choose which hand you want to\nunequip: l - left or r - right.");
        if (_player.TryUnequip(key))
            _drawer.UpdateMessage("Item unequipped!");
        else
            _drawer.UpdateMessage("There was nothing to unequip.");
    }
}