using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;

public class NormalAttackVisitorFactory : IAttackVisitorFactory<NormalAttack>
{
    public NormalAttack GetInstance(IItem? item, Player player)
        => new(item, player);

    public override string ToString() => "Normal";
}
