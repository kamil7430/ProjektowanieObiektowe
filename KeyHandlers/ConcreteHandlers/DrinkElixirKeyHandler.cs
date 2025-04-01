namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class DrinkElixirKeyHandler : BaseKeyHandler
{
    public DrinkElixirKeyHandler(IKeyHandler next, Drawer drawer, Player player, Room room, KeyMappings keyMappings) 
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.DrinkElixirKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
        {
            _drawer.UpdateMessage($"You drank!");
            GameController.Turn++;
        }
        else
            _next.Handle(consoleKeyInfo);
    }
}