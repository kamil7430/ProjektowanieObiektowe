namespace ProjektowanieObiektowe.Attacks;

public static class AttackHelper
{
    public static void ApplyHeavyWeaponPlayerBonus(ref int damage, PlayerStats stats)
    {
        double bonus = 0.3 * stats.Strength;
        bonus += 0.2 * stats.Aggression;
        damage += (int)bonus;
    }

    public static void ApplyLightWeaponPlayerBonus(ref int damage, PlayerStats stats)
    {
        double bonus = 0.3 * stats.Agility;
        bonus += 0.2 * stats.Luck;
        damage += (int)bonus;
    }
    
    public static void ApplyMagicWeaponPlayerBonus(ref int damage, PlayerStats stats)
    {
        double bonus = 0.5 * stats.Wisdom;
        damage += (int)bonus;
    }
}