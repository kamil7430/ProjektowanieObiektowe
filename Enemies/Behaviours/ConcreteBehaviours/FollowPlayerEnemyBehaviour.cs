using ProjektowanieObiektowe.GameModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

public class FollowPlayerEnemyBehaviour : BaseEnemyBehaviour
{
    private bool _shouldMove = false;
    private int _sightDistance;

    public FollowPlayerEnemyBehaviour(IEnemy entity, int sightDistance) : base(entity) 
    {
        _sightDistance = sightDistance;
    }

    public override void Behave()
    {
        if (!_shouldMove)
        {
            _shouldMove = true;
            return;
        }
        var room = GameModel.GetInstance().Room;
        var entityPosition = room.GetEnemiesPositions()[_entity];
        var playersInSight = room.GetPlayersWithinDistance(entityPosition, _sightDistance);
        if (playersInSight.Count == 0)
            return;
        var (distance, playerToFollow) = playersInSight.First();
        var playerPosition = room.Players[playerToFollow]!.PlayerPosition;
        var path = room.GetPath(entityPosition, playerPosition, distance);
        if (path.Count <= 2)
            return;
        var nextMove = path[1];
        if (room.MoveEnemy(_entity, nextMove.x, nextMove.y))
            _shouldMove = false;
    }
}
