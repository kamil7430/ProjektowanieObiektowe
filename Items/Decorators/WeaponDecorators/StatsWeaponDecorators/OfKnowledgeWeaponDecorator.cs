namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;

public class OfKnowledgeWeaponDecorator : WeaponDecorator
{
    private int _wisdom;

    public OfKnowledgeWeaponDecorator(IWeapon weapon) : base(weapon)
    {
        _wisdom = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    public OfKnowledgeWeaponDecorator(IWeapon weapon, int wisdom) : base(weapon)
    {
        _wisdom = wisdom;
    }

    public override PlayerStats GetEffects()
        => _weapon.GetEffects() + new PlayerStats { Wisdom = _wisdom };

    public override string ToString() => _weapon.ToString() + " of Knowledge";
}