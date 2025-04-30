using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    public void JoinGame(Player player)
        => _players.Add(player);

    public void QuitGame(Player player)
        => _players.Remove(player);
}
