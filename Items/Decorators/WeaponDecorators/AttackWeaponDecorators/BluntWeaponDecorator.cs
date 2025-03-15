namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;

public class BluntWeaponDecorator : WeaponDecorator
{
    public BluntWeaponDecorator(IWeapon weapon) : base(weapon) { }

    public override int Attack() => (int)Math.Ceiling((double)_weapon.Attack() / 2);

    public override string ToString() => "Blunt " + _weapon.ToString();
}