namespace ProjektowanieObiektowe;

public struct PlayerStats(int strength = 0, int agility = 0, int health = 0, int luck = 0, int aggression = 0, int wisdom = 0)
{
    public int Strength { get; set; } = strength;
    public int Agility { get; set; } = agility;
    public int Health { get; set; } = health;
    public int Luck { get; set; } = luck;
    public int Aggression { get; set; } = aggression;
    public int Wisdom { get; set; } = wisdom;

    public static PlayerStats operator +(PlayerStats s1, PlayerStats s2)
        => new(
            s1.Strength + s2.Strength,
            s1.Agility + s2.Agility,
            s1.Health + s2.Health,
            s1.Luck + s2.Luck,
            s1.Aggression + s2.Aggression,
            s1.Wisdom + s2.Wisdom
        );

    public static PlayerStats operator -(PlayerStats s1, PlayerStats s2)
        => new(
            s1.Strength - s2.Strength,
            s1.Agility - s2.Agility,
            s1.Health - s2.Health,
            s1.Luck - s2.Luck,
            s1.Aggression - s2.Aggression,
            s1.Wisdom - s2.Wisdom
        );

    public static PlayerStats operator *(int scalar, PlayerStats s)
        => new(
            scalar * s.Strength,
            scalar * s.Agility,
            scalar * s.Health,
            scalar * s.Luck,
            scalar * s.Aggression,
            scalar * s.Wisdom
        );
}