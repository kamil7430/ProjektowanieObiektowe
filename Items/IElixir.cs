using ProjektowanieObiektowe.Effects;

namespace ProjektowanieObiektowe.Items;

public interface IElixir : IItem
{
    public IElixirEffect Drink();
}