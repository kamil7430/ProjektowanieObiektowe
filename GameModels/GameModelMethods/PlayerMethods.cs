using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    public void JoinGame(int id)
    {
        Room.Players.Add(id, new(Room.GetRandomPassableTile()));
        if (!Room.Players.ContainsKey(CurrentTurnPlayerId))
            SetNextPlayerTurn();
    }

    public void QuitGame(int id)
    {
        Room.Players.Remove(id);
        if (!Room.Players.ContainsKey(CurrentTurnPlayerId))
            SetNextPlayerTurn();
    }

    public void Move(int id, ConsoleKey direction)
        => Room.PlayerMove(id, direction);
}
