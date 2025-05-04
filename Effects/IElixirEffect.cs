using ProjektowanieObiektowe.Effects.ElixirEffects;
using ProjektowanieObiektowe.GameModels;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Effects;

[JsonDerivedType(typeof(AntidoteElixirEffect), 0)]
[JsonDerivedType(typeof(DecreasingElixirEffect), 1)]
[JsonDerivedType(typeof(PermanentElixirEffect), 2)]
[JsonDerivedType(typeof(StaticElixirEffect), 3)]
public interface IElixirEffect : ITurnObserver, IDisposable
{
    public PlayerStats? GetEffects();
    public PlayerStats GetPermanentEffects();
    public bool IsAntidoteEffect();
}