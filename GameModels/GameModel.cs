using ProjektowanieObiektowe.GameModels.Subjects;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public static partial class GameModel
{
    public static int Turn { get; private set; } = 0;
    public static Room Room { get; private set; }
    private static readonly List<Player> _players;
    public static TurnSubject TurnSubject { get; private set; }

    static GameModel()
    {
        Room = Director.Construct(new MapBuilder());
        _players = new();
        TurnSubject = new();
    }

    public static void IncreaseTurn()
    {
        Turn++;
        TurnSubject.Notify(Turn);
    }
}
