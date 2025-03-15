namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;

public class QuickfingersWeaponDecorator : WeaponDecorator
{
    private int _agility;

    public QuickfingersWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _agility = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    public QuickfingersWeaponDecorator(IWeapon weapon, int agility) : base(weapon)
    {
        _agility = agility;
    }

    public override PlayerStats GetEffects()
        => _weapon.GetEffects() + new PlayerStats { Agility = _agility };

    public override string ToString() => "Quickfinger's " + _weapon.ToString();
}