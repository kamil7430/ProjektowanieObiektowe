using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;

public class OfKnowledgeWeaponDecorator : WeaponDecorator
{
    [JsonInclude]
    private int _wisdom;

    public OfKnowledgeWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _wisdom = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    [JsonConstructor]
    public OfKnowledgeWeaponDecorator(IWeapon _weapon, int _wisdom) : base(_weapon)
    {
        this._wisdom = _wisdom;
    }

    public override PlayerStats GetEffects()
        => _weapon.GetEffects() + new PlayerStats { Wisdom = _wisdom };

    public override string ToString() => _weapon.ToString() + " of Knowledge";
}