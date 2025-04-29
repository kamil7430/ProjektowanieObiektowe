using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.GameModels.Subjects;
using ProjektowanieObiektowe.KeyHandlers;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

namespace ProjektowanieObiektowe.GameControllers;

public class ObsoleteGameController : IGameController
{
    public bool Exited { get; set; } = false;
    private readonly GameView _drawer;
    private readonly Player _thisPlayer;
    private readonly IKeyHandler _handlerChain;

    public ObsoleteGameController()
    {
        _drawer = GameView.GetInstance();
        _thisPlayer = new(this);
        _handlerChain = Director.Construct(
            new KeyHandlersBuilder(_drawer, _thisPlayer, GameModel.Room));
        GameModel.JoinGame(_thisPlayer);
    }
    
    public void Run()
    {
        _drawer.DrawManual();
        Console.ReadKey(true);
        ConsoleKeyInfo key;
        while (!Exited)
        {
            _drawer.DrawGame(GameModel.Room, _thisPlayer);
            key = Console.ReadKey(true);
            _handlerChain.Handle(key);
        }
        _drawer.DrawGame(GameModel.Room, _thisPlayer);
        GameModel.QuitGame(_thisPlayer);
    }
}