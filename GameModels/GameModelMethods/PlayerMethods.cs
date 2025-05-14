using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    { 
        Room.PlayerMove(id, direction);
        IncreaseTurn();
    }

    public void Drink(int id, int itemIndex)
    {
        Player player = Room.Players[id];
        IItem item = player.Items[itemIndex];
        var effect = ((IElixir)item).Drink();
        player.AddElixirEffect(effect);
        player.RemoveFromInventory(item);
        IncreaseTurn();
    }

    public void DropAll(int id)
    {
        Player player = Room.Players[id];
        while (player.Items.Count > 0)
        {
            var item = player.Items[0];
            player.RemoveFromInventory(item);
            Room.PutItemOnFloor(id, item);
        }
    }
}
