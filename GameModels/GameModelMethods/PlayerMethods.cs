using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;
using static System.Net.Mime.MediaTypeNames;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    public void JoinGame(int id)
    {
        Room.Players[id] = new(Room.GetRandomPassableTile());
        if (CurrentTurnPlayerId == -1 || Room.Players[id] == null)
            SetNextPlayerTurn();
    }

    public void QuitGame(int id)
    {
        Room.Players[id] = null;
        if (Room.GetPlayersCount() > 0 && Room.Players[CurrentTurnPlayerId] == null)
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
        IncreaseTurn();
    }

    public void DropItem(int id, int itemIndex)
    {
        Player player = Room.Players[id];
        var item = player.Items[itemIndex];
        player.RemoveFromInventory(item);
        Room.PutItemOnFloor(id, item);
        IncreaseTurn();
    }

    public void EquipItem(int id, int itemIndex, ConsoleKey hand)
    {
        Room.Players[id].TryEquip(itemIndex, hand);
        IncreaseTurn();
    }

    public void PickUpItem(int id, int itemIndex)
    {
        var items = Room.GetItemsNearPlayer(id).ToList();
        var item = items[itemIndex];
        Room.RemoveItemFromFloor(id, item);
        Room.Players[id].AddToInventory(item);
        IncreaseTurn();
    }

    public void UnequipItem(int id, ConsoleKey hand)
    {
        Room.Players[id].TryUnequip(hand);
        IncreaseTurn();
    }

    public void Attack(int id, char direction, int dealtToEnemy, int dealtToPlayerInt)
    {
        IEnemy enemy = Room.GetEnemiesNearPlayer(id).FirstOrDefault(x => x.relativePosition == direction).enemy;
        enemy.Health -= dealtToEnemy;
        if (enemy.Health <= 0)
            Room.RemoveEnemy(id, enemy);
        else
        {
            if (enemy.Health <= 20)
                enemy.ChangeBehaviour(new RunAwayFromPlayerEnemyBehaviour(enemy, 5));
            Player player = Room.Players[id];
            var dealtToPlayer = new PlayerStats() { Health = dealtToPlayerInt };
            player.Stats -= dealtToPlayer;
        }
        IncreaseTurn();
    }
}
