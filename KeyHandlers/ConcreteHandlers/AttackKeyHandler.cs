using ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;
using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.Fights;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class AttackKeyHandler : BaseKeyHandler
{
    public AttackKeyHandler(IKeyHandler next, GameView drawer, Player player, Room room, KeyMappings keyMappings)
        : base(next, drawer, player, room)
    {
        _consoleKey = keyMappings.AttackKey;
    }

    public override void Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            BeginAttack();
        else
            _next.Handle(consoleKeyInfo);
    }

    private void BeginAttack()
    {
        _drawer.UpdateMessage("Type a letter corresponding to the direction\nof the enemy you want to attack.");
        _drawer.DrawGame(_room, _player);
        char direction = Console.ReadKey(true).KeyChar.ToString().ToUpper()[0];
        (char, IEnemy)? enemyTuple = _room.GetEnemiesNearPlayer().Where(x => x.relativePosition == direction).FirstOrDefault();
        if (enemyTuple.Value.Item2 == null)
        {
            _drawer.UpdateMessage($"There is no enemy in direction of \"{direction}\"!");
            return;
        }
        ConsoleKey attackType = ReadKey("Choose type of attack:\n1. Normal\n2. Quiet\n3. Magic");
        string messages = "";
        switch (attackType)
        {
            case ConsoleKey.D1:
                messages = FightController.Fight(enemyTuple.Value.Item2, _player, 
                    _room, new NormalAttackVisitorFactory());
                break;
            case ConsoleKey.D2:
                messages = FightController.Fight(enemyTuple.Value.Item2, _player,
                    _room, new QuietAttackVisitorFactory());
                break;
            case ConsoleKey.D3:
                messages = FightController.Fight(enemyTuple.Value.Item2, _player,
                    _room, new MagicAttackVisitorFactory());
                break;
            default:
                _drawer.UpdateMessage("This is not a valid input.");
                return;
        }
        _drawer.UpdateMessage(messages);
        GameModel.GetInstance().IncreaseTurn();
    }
}
