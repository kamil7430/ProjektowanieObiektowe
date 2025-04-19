using ProjektowanieObiektowe.Attacks;
using ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;
using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.GameControllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Fights;

public static class FightController
{
    public static string Fight<T>(IEnemy enemy, Player player, Room room, 
        IAttackVisitorFactory<T> factory) where T : IAttackVisitor
    {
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
        enemy.Health -= dealtToEnemy;
        builder.Append($"Dealt {dealtToEnemy} damage to {enemy.ShortName}!\n");
        if (enemy.Health <= 0)
        {
            builder.Append($"{enemy.ShortName} has died!");
            room.RemoveEnemy(enemy);
        }
        else
        {
            // Deal damage to player
            var dealtToPlayer = new PlayerStats() { Health = Math.Max(enemy.Attack - defence, 0) };
            player.Stats -= dealtToPlayer;
            builder.Append($"{enemy.ShortName} dealt {dealtToPlayer.Health} damage to player!\n");
            if (player.Stats.Health <= 0)
            {
                builder.Append("Player has died!\nGame over!!!");
                GameController.Exited = true;
            }
        }

        return builder.ToString();
    }
}
