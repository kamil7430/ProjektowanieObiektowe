using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Items.Weapons.MagicWeapons;

public class Wand : MagicWeapon
{
    public override int Attack() => 10;

    public override float GetWeight() => 0.5f;

    public override string ToString() => "Wand " + base.ToString();
}
