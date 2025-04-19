using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;

public class QuietAttackVisitorFactory : IAttackVisitorFactory<QuietAttack>
{
    public QuietAttack GetInstance(IItem? item, Player player)
        => new(item, player);

    public override string ToString() => "Quiet";
}
