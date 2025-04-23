using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks;

public class QuietAttack : AttackVisitorBase
{
    public QuietAttack(IItem? item, Player player) : base(item, player) { }

    public override void Visit(HeavyWeapon _)
    {
        IWeapon weapon = (IWeapon)_item!;
        _damage = weapon.Attack();
        AttackHelper.ApplyHeavyWeaponPlayerBonus(ref _damage, _player.Stats);
        _damage /= 2;
        _defence = _player.Stats.Strength;
    }

    public override void Visit(LightWeapon _)
    {
        IWeapon weapon = (IWeapon)_item!;
        _damage = weapon.Attack();
        AttackHelper.ApplyLightWeaponPlayerBonus(ref _damage, _player.Stats);
        _damage *= 2;
        _defence = _player.Stats.Agility;
    }

    public override void Visit(MagicWeapon _)
    {
        _damage = 1;
        _defence = 0;
    }

    public override void Visit(INotWeapon _) => _damage = _defence = 0;
}
