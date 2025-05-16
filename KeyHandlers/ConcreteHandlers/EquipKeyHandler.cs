using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class EquipKeyHandler : BaseKeyHandler
{
    public EquipKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings)
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.EquipKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            return EquipItem();
        return _next.Handle(consoleKeyInfo);
    }

    private ClientRequest? EquipItem()
    {
        Player player = GameModel.GetInstance().Room.Players[_id];
        if (!player.IsEquippableItemInInventory())
        {
            _drawer.UpdateMessage("There is nothing to equip!");
            return null;
        }
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to equip.");
        _drawer.DrawGame(_id);
        try
        {
            int choice = int.Parse(Console.ReadKey(true).KeyChar.ToString());
            if (player.Items.Count <= choice)
            {
                _drawer.UpdateMessage($"There is no item at index {choice}!");
                return null;
            }
            ConsoleKey key = default;
            if (!player.Items[choice].IsEquippable())
            {
                _drawer.UpdateMessage("This item is not equippable.");
                return null;
            }    
            if (!player.Items[choice].IsTwoHanded())
                key = ReadKey($"Choose in which hand you want to\nput {player.Items[choice]}: l - left or r - right.");
            if (player.TryEquip(choice, key))
            {
                _drawer.UpdateMessage("Item equipped!");
                return new ClientRequest()
                {
                    Type = ClientRequestType.EquipItem,
                    Arguments = [choice, (int)key]
                };
            }
            _drawer.UpdateMessage("This item is not equippable.");
            return null;
            
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid input.");
        }
        return null;
    }
}
