using ProjektowanieObiektowe.Attacks;
using ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;
using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.GameControllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.TcpRequests;

namespace ProjektowanieObiektowe.Fights;

public static class FightController
{
    public static (ClientRequest?, string) Fight<T>(char direction, IEnemy enemy, int id, 
        Room room, IAttackVisitorFactory<T> factory) where T : IAttackVisitor
    {
        Player player = GameModel.GetInstance().Room.Players[id];
        StringBuilder builder = new();
        builder.Append($"Player uses {factory.ToString()} attack!\n");

        // Count damage and defence
        T leftHandAttack = factory.GetInstance(player.LeftHand, player);
        int damage = leftHandAttack.GetDamage();
        int defence = leftHandAttack.GetDefence();
        if (player.RightHand == null || !player.RightHand.IsTwoHanded())
        {
            T rightHandAttack = factory.GetInstance(player.RightHand, player);
            damage += rightHandAttack.GetDamage();
            defence += rightHandAttack.GetDefence();
        }

        // Deal damage to enemy
        int dealtToEnemy = Math.Max(damage - enemy.Armor, 0);
        PlayerStats dealtToPlayer = new();
        enemy.Health -= dealtToEnemy;
        builder.Append($"Dealt {dealtToEnemy} damage to {enemy.ShortName}!\n");
        if (enemy.Health <= 0)
        {
            builder.Append($"{enemy.ShortName} has died!");
            room.RemoveEnemy(id, enemy);
        }
        else
        {
            // Deal damage to player
            dealtToPlayer = new PlayerStats() { Health = Math.Max(enemy.Attack - defence, 0) };
            player.Stats -= dealtToPlayer;
            builder.Append($"{enemy.ShortName} dealt {dealtToPlayer.Health} damage to player!\n");
            if (player.Stats.Health <= 0)
            {
                builder.Append("Player has died!\nGame over!!!");
            }
        }

        var request = new ClientRequest()
        {
            Type = ClientRequestType.Attack,
            Arguments = [direction, dealtToEnemy, dealtToPlayer.Health]
        };
        return (request, builder.ToString());
    }
}
