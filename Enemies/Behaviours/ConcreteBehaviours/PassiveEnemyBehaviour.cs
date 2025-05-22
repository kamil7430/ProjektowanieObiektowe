using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

public class PassiveEnemyBehaviour : BaseEnemyBehaviour
{
    private const int MOVE_CHANCE_ONE_TO = 3;
    
    public PassiveEnemyBehaviour(IEnemy entity) : base(entity) { }
    
    public override void Behave()
    {
        if (Random.Shared.Next(MOVE_CHANCE_ONE_TO) != 0)
            return;
        var possibleTiles = GameModel.GetInstance().Room.GetPassableTilesNear(_entity).ToList();
        var selectedTile = possibleTiles[Random.Shared.Next(possibleTiles.Count)];
        if (!GameModel.GetInstance().Room.MoveEnemy(_entity, selectedTile.x, selectedTile.y))
            throw new InvalidOperationException();
    }
}