using ProjektowanieObiektowe.Attacks;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;
using ProjektowanieObiektowe.Items.Weapons.HeavyWeapons;
using ProjektowanieObiektowe.Items.Weapons.LightWeapons;
using ProjektowanieObiektowe.Items.Weapons.MagicWeapons;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items;

[JsonDerivedType(typeof(HeavyWeaponDecorator), 0)]
[JsonDerivedType(typeof(BluntWeaponDecorator), 4)]
[JsonDerivedType(typeof(SharpWeaponDecorator), 5)]
[JsonDerivedType(typeof(LuckyWeaponDecorator), 6)]
[JsonDerivedType(typeof(OfKnowledgeWeaponDecorator), 7)]
[JsonDerivedType(typeof(QuickfingersWeaponDecorator), 8)]
[JsonDerivedType(typeof(Axe), 16)]
[JsonDerivedType(typeof(Longsword), 17)]
[JsonDerivedType(typeof(Knife), 18)]
[JsonDerivedType(typeof(Spear), 19)]
[JsonDerivedType(typeof(Wand), 20)]
public interface IWeapon : IItem
{
    public int Attack();
}