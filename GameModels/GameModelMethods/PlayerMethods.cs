using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public static partial class GameModel
{
    public static void JoinGame(Player player)
        => _players.Add(player);

    public static void QuitGame(Player player)
        => _players.Remove(player);
}
