using ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;
using ProjektowanieObiektowe.Enemies;
using ProjektowanieObiektowe.Fights;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.TcpRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;

public class AttackKeyHandler : BaseKeyHandler
{
    public AttackKeyHandler(IKeyHandler next, GameView drawer, int id, KeyMappings keyMappings)
        : base(next, drawer, id)
    {
        _consoleKey = keyMappings.AttackKey;
    }

    public override ClientRequest? Handle(ConsoleKeyInfo consoleKeyInfo)
    {
        if (consoleKeyInfo.Key == _consoleKey)
            return BeginAttack();
        return _next.Handle(consoleKeyInfo);
    }

    private ClientRequest? BeginAttack()
    {
        Room room = GameModel.GetInstance().Room;
        _drawer.UpdateMessage("Type a letter corresponding to the direction\nof the enemy you want to attack.");
        _drawer.DrawGame(_id);
        char direction = Console.ReadKey(true).KeyChar.ToString().ToUpper()[0];
        (char, IEnemy)? enemyTuple = room.GetEnemiesNearPlayer(_id).FirstOrDefault(x => x.relativePosition == direction);
        if (enemyTuple.Value.Item2 == null)
        {
            _drawer.UpdateMessage($"There is no enemy in direction of \"{direction}\"!");
            return null;
        }
        ConsoleKey attackType = ReadKey("Choose type of attack:\n1. Normal\n2. Quiet\n3. Magic");
        string messages = "";
        ClientRequest? request = null;
        switch (attackType)
        {
            case ConsoleKey.D1:
                (request, messages) = FightController.Fight(direction, enemyTuple.Value.Item2, _id, 
                    room, new NormalAttackVisitorFactory());
                break;
            case ConsoleKey.D2:
                (request, messages) = FightController.Fight(direction, enemyTuple.Value.Item2, _id,
                    room, new QuietAttackVisitorFactory());
                break;
            case ConsoleKey.D3:
                (request, messages) = FightController.Fight(direction, enemyTuple.Value.Item2, _id,
                    room, new MagicAttackVisitorFactory());
                break;
            default:
                _drawer.UpdateMessage("This is not a valid input.");
                return null;
        }
        _drawer.UpdateMessage(messages);
        return request;
    }
}
