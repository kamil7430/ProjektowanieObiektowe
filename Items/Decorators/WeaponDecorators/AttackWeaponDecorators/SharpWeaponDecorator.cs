namespace ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;

public class SharpWeaponDecorator : WeaponDecorator
{
    private int _attack;
    
    public SharpWeaponDecorator(IWeapon weapon, int attack) : base(weapon)
    {
        _attack = attack;
    }

    public override int Attack() => _weapon.Attack() + _attack;

    public override string ToString() => "Sharp " + _weapon.ToString();
}
