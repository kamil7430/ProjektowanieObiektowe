using ProjektowanieObiektowe.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.Attacks.AttackVisitorsFactories;

public interface IAttackVisitorFactory<T> where T : IAttackVisitor
{
    public T GetInstance(IItem? item, Player player);
}
