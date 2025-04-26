using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class EquipKeyHandler : BaseKeyHandler
{
    public EquipKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings)
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.EquipKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            EquipItem();
        else
            _next.Handle(consoleKeyInfo);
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
            ConsoleKey key = default;
            if (!_player.Items[choice].IsEquippable())
            {
                _drawer.UpdateMessage("This item is not equippable.");
                return;
            }    
            if (!_player.Items[choice].IsTwoHanded())
                key = ReadKey($"Choose in which hand you want to\nput {_player.Items[choice]}: l - left or r - right.");
            if (_player.TryEquip(choice, key))
                _drawer.UpdateMessage("Item equipped!");
            else
                _drawer.UpdateMessage("This item is not equippable.");
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid input.");
        }
    }
}
