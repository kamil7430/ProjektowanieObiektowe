using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

public class RunAwayFromPlayerEnemyBehaviour : BaseEnemyBehaviour
{
    private bool _shouldMove = false;
    private int _sightDistance;

    public RunAwayFromPlayerEnemyBehaviour(IEnemy entity, int sightDistance) : base(entity) 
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
        var (distance, playerToRunAwayFrom) = playersInSight.First();
        var playerPosition = room.Players[playerToRunAwayFrom]!.PlayerPosition;
        var pathMove = room.GetPath(entityPosition, playerPosition, distance)[1];
        (int x, int y) positionChange = pathMove.Subtract(entityPosition).Negate();
        if (room.MoveEnemy(_entity, positionChange.x + entityPosition.x, positionChange.y + entityPosition.y))
        {
            _shouldMove = false;
            return;
        }
        (int x, int y) side = (1, 1).Subtract(positionChange.Absolute());
        if (room.MoveEnemy(_entity, side.x + entityPosition.x, side.y + entityPosition.y))
        {
            _shouldMove = false;
            return;
        }
        side = side.Negate();
        if (room.MoveEnemy(_entity, side.x + entityPosition.x, side.y + entityPosition.y))
            _shouldMove = false;
    }
}