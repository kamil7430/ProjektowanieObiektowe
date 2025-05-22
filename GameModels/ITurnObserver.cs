using ProjektowanieObiektowe.Effects.ElixirEffects;
using System.Text.Json.Serialization;
using ProjektowanieObiektowe.Enemies.Behaviours.ConcreteBehaviours;

namespace ProjektowanieObiektowe.GameModels;

[JsonDerivedType(typeof(AntidoteElixirEffect), 0)]
[JsonDerivedType(typeof(DecreasingElixirEffect), 1)]
[JsonDerivedType(typeof(PermanentElixirEffect), 2)]
[JsonDerivedType(typeof(StaticElixirEffect), 3)]
public interface ITurnObserver : IDisposable
{
    public void Update(int turn);
}