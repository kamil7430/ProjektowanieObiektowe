using ProjektowanieObiektowe.Effects.ElixirEffects;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.GameModels;

[JsonDerivedType(typeof(AntidoteElixirEffect), 0)]
[JsonDerivedType(typeof(DecreasingElixirEffect), 1)]
[JsonDerivedType(typeof(PermanentElixirEffect), 2)]
[JsonDerivedType(typeof(StaticElixirEffect), 3)]
public interface ITurnObserver
{
    public void Update(int turn);
}