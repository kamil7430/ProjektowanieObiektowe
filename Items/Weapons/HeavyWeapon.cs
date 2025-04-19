using ProjektowanieObiektowe.Attacks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Items.Weapons;

public abstract class HeavyWeapon : Weapon
{
    public override string ToString() => "(Heavy) " + base.ToString();

    public override void Accept(IAttackVisitor visitor)
        => visitor.Visit(this);
}
