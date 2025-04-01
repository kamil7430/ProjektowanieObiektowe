using ProjektowanieObiektowe.KeyHandlers;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

namespace ProjektowanieObiektowe;

public static class GameController
{
    public static int Turn { get; set; } = 0;
    public static bool Exited { get; set; } = false;
    private static readonly Room _room;
    private static readonly Player _player;
    private static readonly Drawer _drawer;
    private static readonly IKeyHandler _handlerChain;

    static GameController()
    {
        _drawer = Drawer.GetInstance();
        _player = new();
        _room = Director.Construct(new MapBuilder());
        _handlerChain = Director.Construct(new KeyHandlersBuilder(_drawer, _player, _room));
    }
    
    public static void Run()
    {
        _drawer.DrawManual();
        Console.ReadKey(true);
        ConsoleKeyInfo key;
        while (!Exited)
        {
            _drawer.DrawGame(_room, _player);
            key = Console.ReadKey(true);
            _handlerChain.Handle(key);
        }
    }
}