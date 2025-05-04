using ProjektowanieObiektowe.Attacks;
using ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.AttackWeaponDecorators;
using ProjektowanieObiektowe.Items.Decorators.WeaponDecorators.StatsWeaponDecorators;
using ProjektowanieObiektowe.Items.Elixirs;
using ProjektowanieObiektowe.Items.Junks;
using ProjektowanieObiektowe.Items.Weapons.HeavyWeapons;
using ProjektowanieObiektowe.Items.Weapons.LightWeapons;
using ProjektowanieObiektowe.Items.Weapons.MagicWeapons;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items;

[JsonDerivedType(typeof(HeavyWeaponDecorator), 0)]
[JsonDerivedType(typeof(LuckyItemDecorator), 1)]
[JsonDerivedType(typeof(OfKnowledgeItemDecorator), 2)]
[JsonDerivedType(typeof(QuickfingersItemDecorator), 3)]
[JsonDerivedType(typeof(BluntWeaponDecorator), 4)]
[JsonDerivedType(typeof(SharpWeaponDecorator), 5)]
[JsonDerivedType(typeof(LuckyWeaponDecorator), 6)]
[JsonDerivedType(typeof(OfKnowledgeWeaponDecorator), 7)]
[JsonDerivedType(typeof(QuickfingersWeaponDecorator), 8)]
[JsonDerivedType(typeof(Antidote), 9)]
[JsonDerivedType(typeof(ElixirOfHealth), 10)]
[JsonDerivedType(typeof(ElixirOfLuck), 11)]
[JsonDerivedType(typeof(ElixirOfWisdom), 12)]
[JsonDerivedType(typeof(Mug), 13)]
[JsonDerivedType(typeof(Poppy), 14)]
[JsonDerivedType(typeof(Stone), 15)]
[JsonDerivedType(typeof(Axe), 16)]
[JsonDerivedType(typeof(Longsword), 17)]
[JsonDerivedType(typeof(Knife), 18)]
[JsonDerivedType(typeof(Spear), 19)]
[JsonDerivedType(typeof(Wand), 20)]
public interface IItem : IMapEntity
{
    public bool IsElixir();
    public bool IsEquippable();
    public bool IsTwoHanded();
    public bool IsMoney();
    public (int coins, int gold) GetMoneyValue();
    public float GetWeight();
    public PlayerStats GetEffects();
    public void Accept(IAttackVisitor visitor);
}