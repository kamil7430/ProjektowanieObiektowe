using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Weapons;

namespace ProjektowanieObiektowe.Attacks;

public class NormalAttack : AttackVisitorBase
{
    public NormalAttack(IItem? item, Player player) : base(item, player) { }

    public override void Visit(HeavyWeapon _)
    {
        IWeapon weapon = (IWeapon)_item!;
        _damage = weapon.Attack();
        AttackHelper.ApplyHeavyWeaponPlayerBonus(ref _damage, _player.Stats);
        _defence = _player.Stats.Strength + _player.Stats.Luck;
    }

    public override void Visit(LightWeapon _)
    {
        IWeapon weapon = (IWeapon)_item!;
        _damage = weapon.Attack();
        AttackHelper.ApplyLightWeaponPlayerBonus(ref _damage, _player.Stats);
        _defence = _player.Stats.Agility + _player.Stats.Luck;
    }

    public override void Visit(MagicWeapon _)
    {
        _damage = 1;
        _defence = _player.Stats.Agility + _player.Stats.Luck;
    }

    public override void Visit(INotWeapon _)
    {
        _damage = 0;
        _defence = _player.Stats.Agility;
    }
}
