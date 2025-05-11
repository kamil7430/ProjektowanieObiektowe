using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;

public class LuckyWeaponDecorator : WeaponDecorator
{
    [JsonInclude]
    private int _luck;

    public LuckyWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _luck = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    [JsonConstructor]
    public LuckyWeaponDecorator(IWeapon _weapon, int _luck) : base(_weapon)
    {
        this._luck = _luck;
    }

    public override PlayerStats GetEffects()
        => _weapon.GetEffects() + new PlayerStats { Luck = _luck };

    public override string ToString() => "Lucky " + _weapon.ToString();
}
