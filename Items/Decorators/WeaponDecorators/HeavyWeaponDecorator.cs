using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators;

public class HeavyWeaponDecorator : WeaponDecorator
{
    [JsonConstructor]
    public HeavyWeaponDecorator(IWeapon _weapon) : base(_weapon) { }

    public override int Attack() => _weapon.Attack() * 2;

    public override float GetWeight() => _weapon.GetWeight() * 3;

    public override bool IsTwoHanded() => true;

    public override string ToString() => "Heavy " + _weapon.ToString();
}