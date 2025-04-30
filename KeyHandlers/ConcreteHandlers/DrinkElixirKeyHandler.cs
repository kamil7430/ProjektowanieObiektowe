using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.Items;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DrinkElixirKeyHandler : BaseKeyHandler
{
    public DrinkElixirKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.DrinkElixirKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            DrinkElixir();
        else
            _next.Handle(consoleKeyInfo);
    }
    
    private void DrinkElixir()
    {
        _drawer.UpdateMessage("Type a digit corresponding to the item\nyou want to drink.");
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
            if (!item.IsElixir())
            {
                _drawer.UpdateMessage("This item is not a elixir.");
                return;
            }
            var effect = ((IElixir)item).Drink();
            _player.AddElixirEffect(effect);
            _player.RemoveFromInventory(item);
            GameModel.GetInstance().IncreaseTurn();
            _drawer.UpdateMessage($"You drank {item.ToString()}.");
        }
        catch (FormatException)
        {
            _drawer.UpdateMessage("This is not a valid input.");
        }
    }
}