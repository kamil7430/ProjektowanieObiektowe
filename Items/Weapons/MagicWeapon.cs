using ProjektowanieObiektowe.Attacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Items.Weapons;

public abstract class MagicWeapon : Weapon
{
    public override string ToString() => "(Magic) " + base.ToString();

    public override void Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
}
