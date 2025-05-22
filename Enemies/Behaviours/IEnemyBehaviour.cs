using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.Enemies.Behaviours;

public interface IEnemyBehaviour : ITurnObserver
{
    public void Behave();
}