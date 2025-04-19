namespace ProjektowanieObiektowe.KeyHandlers;

public class KeyMappings
{
    public ConsoleKey ExitKey { get; set; } = ConsoleKey.F1;
    public ConsoleKey DropKey { get; set; } = ConsoleKey.Q;
    public ConsoleKey DropAllKey { get; set; } = ConsoleKey.P;
    public ConsoleKey UnequipKey { get; set; } = ConsoleKey.J;
    public ConsoleKey PickUpKey { get; set; } = ConsoleKey.E;
    public ConsoleKey EquipKey { get; set; } = ConsoleKey.H;
    public ConsoleKey MoveWestKey { get; set; } = ConsoleKey.A;
    public ConsoleKey MoveSouthKey { get; set; } = ConsoleKey.S;
    public ConsoleKey MoveEastKey { get; set; } = ConsoleKey.D;
    public ConsoleKey MoveNorthKey { get; set; } = ConsoleKey.W;
    public ConsoleKey DrinkElixirKey { get; set; } = ConsoleKey.M;
    public ConsoleKey AttackKey { get; set; } = ConsoleKey.B;
    
    public KeyMappings() { }
}