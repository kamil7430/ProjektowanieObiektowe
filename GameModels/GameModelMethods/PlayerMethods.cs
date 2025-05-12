using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    public void JoinGame(int id)
        => Room.Players.Add(id, new(Room.GetRandomPassableTile()));

    public void QuitGame(int id)
        => Room.Players.Remove(id);
}
