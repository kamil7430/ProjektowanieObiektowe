namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;

public class LuckyWeaponDecorator : WeaponDecorator
{
    private int _luck;

    public LuckyWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _luck = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }
    
    public LuckyWeaponDecorator(IWeapon weapon, int luck) : base(weapon)
    {
        _luck = luck;
    }

    public override PlayerStats GetEffects()
        => _weapon.GetEffects() + new PlayerStats { Luck = _luck };

    public override string ToString() => "Lucky " + _weapon.ToString();
}
