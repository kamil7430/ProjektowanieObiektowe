using ProjektowanieObiektowe.GameControllers;

namespace ProjektowanieObiektowe.Effects;

public interface IElixirEffect : ITurnObserver, IDisposable
{
    public PlayerStats? GetEffects();
    public PlayerStats GetPermanentEffects();
    public bool IsAntidoteEffect();
}