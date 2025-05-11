using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;

public class SharpWeaponDecorator : WeaponDecorator
{
    [JsonInclude]
    private int _attack;

    public SharpWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _attack = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    [JsonConstructor]
    public SharpWeaponDecorator(IWeapon _weapon, int _attack) : base(_weapon)
    {
        this._attack = _attack;
    }

    public override int Attack() => _weapon.Attack() + _attack;

    public override string ToString() => "Sharp " + _weapon.ToString();
}
