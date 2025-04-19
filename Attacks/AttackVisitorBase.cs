using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks;

public abstract class AttackVisitorBase : IAttackVisitor
{
    protected IItem? _item;
    protected Player _player;
    protected int _damage;
    protected int _defence;

    protected AttackVisitorBase(IItem? item, Player player)
    {
        _item = item;
        _player = player;
    }

    public virtual int GetDamage()
    {
        if (_item == null)
            return 0;
        _item.Accept(this);
        return _damage;
    }

    public virtual int GetDefence()
    {
        if (_item == null)
            return 0;
        _item.Accept(this);
        return _defence;
    }

    public abstract void Visit(HeavyWeapon weapon);

    public abstract void Visit(LightWeapon weapon);

    public abstract void Visit(MagicWeapon weapon);

    public abstract void Visit(INotWeapon notWeapon);
}
