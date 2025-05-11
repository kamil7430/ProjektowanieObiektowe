using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;

public class BluntWeaponDecorator : WeaponDecorator
{
    [JsonConstructor]
    public BluntWeaponDecorator(IWeapon _weapon) : base(_weapon) { }

    public override int Attack() => (int)Math.Ceiling((double)_weapon.Attack() / 2);

    public override string ToString() => "Blunt " + _weapon.ToString();
}