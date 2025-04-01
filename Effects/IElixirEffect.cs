using ProjektowanieObiektowe.GameControllers;

namespace ProjektowanieObiektowe.Effects;

public interface IElixirEffect : ITurnObserver
{
    public PlayerStats? GetEffects();
}