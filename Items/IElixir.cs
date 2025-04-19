using ProjektowanieObiektowe.Effects;

namespace ProjektowanieObiektowe.Items;

public interface IElixir : IItem, INotWeapon
{
    public IElixirEffect Drink();
}