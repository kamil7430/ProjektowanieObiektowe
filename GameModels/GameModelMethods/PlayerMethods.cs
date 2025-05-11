using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    public void JoinGame(int id, Player player)
        => Room.Players.Add(id, player);

    public void QuitGame(int id)
        => Room.Players.Remove(id);
}
