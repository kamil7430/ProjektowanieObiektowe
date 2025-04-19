namespace ProjektowanieObiektowe.Enemies;

public abstract class Monster : IEnemy
{
    public string ShortName { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }
    public int Armor { get; set; }

    public char GetMapChar() => 'M';

    public override string ToString() => $" [H: {Health}, D: {Attack}, A: {Armor}]";
}