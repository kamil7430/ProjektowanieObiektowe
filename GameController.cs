using ProjektowanieObiektowe.KeyHandlers;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

namespace ProjektowanieObiektowe;

public class GameController
{
    private readonly Room _room;
    private readonly Player _player;
    private readonly Drawer _drawer;
    private readonly IKeyHandler _handlerChain;
    private bool _exited;

    public GameController()
    {
        _drawer = Drawer.GetInstance();
        _player = new();
        _room = Director.Construct(new MapBuilder());
        _handlerChain = Director.Construct(new KeyHandlersBuilder(_drawer, _player, _room, MarkExited));
    }
    
    public void Run()
    {
        _drawer.DrawManual();
        Console.ReadKey(true);
        ConsoleKeyInfo key;
        while (!_exited)
        {
            _drawer.DrawGame(_room, _player);
            key = Console.ReadKey(true);
            _handlerChain.Handle(key);
        }
    }

    private void MarkExited(object? sender, EventArgs e) => _exited = true;
}