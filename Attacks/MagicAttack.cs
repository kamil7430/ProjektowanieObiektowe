using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks;

public class MagicAttack : AttackVisitorBase
{
    public MagicAttack(IItem? item, Player player) : base(item, player) { }

    public override void Visit(HeavyWeapon _)
    {
        _damage = 1;
        _defence = _player.Stats.Luck;
    }

    public override void Visit(LightWeapon _)
    {
        _damage = 1;
        _defence = _player.Stats.Luck;
    }

    public override void Visit(MagicWeapon _)
    {
        IWeapon weapon = (IWeapon)_item!;
        _damage = weapon.Attack();
        AttackHelper.ApplyMagicWeaponPlayerBonus(ref _damage, _player.Stats);
        _defence = _player.Stats.Wisdom * 2;
    }

    public override void Visit(INotWeapon _)
    {
        _damage = 0;
        _defence = _player.Stats.Luck;
    }
}
