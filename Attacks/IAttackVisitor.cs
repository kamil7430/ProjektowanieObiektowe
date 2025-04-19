using ProjektowanieObiektowe.Items;
using ProjektowanieObiektowe.Items.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks;

public interface IAttackVisitor
{
    public void Visit(HeavyWeapon weapon);
    public void Visit(LightWeapon weapon);
    public void Visit(MagicWeapon weapon);
    public void Visit(INotWeapon notWeapon);
    public int GetDamage();
    public int GetDefence();
}
