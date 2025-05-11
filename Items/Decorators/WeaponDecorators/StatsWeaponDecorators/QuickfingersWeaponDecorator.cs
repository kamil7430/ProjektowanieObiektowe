using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;

public class QuickfingersWeaponDecorator : WeaponDecorator
{
    [JsonInclude]
    private int _agility;

    public QuickfingersWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _agility = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    [JsonConstructor]
    public QuickfingersWeaponDecorator(IWeapon _weapon, int _agility) : base(_weapon)
    {
        this._agility = _agility;
    }

    public override PlayerStats GetEffects()
        => _weapon.GetEffects() + new PlayerStats { Agility = _agility };

    public override string ToString() => "Quickfinger's " + _weapon.ToString();
}