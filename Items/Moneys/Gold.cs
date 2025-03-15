namespace ProjektowanieObiektowe.Items.Moneys;

public class Gold : Money
{
    public Gold() : base(-1) { }
    
    public Gold(int amount = -1) : base(amount) { }
    
    public override (int coins, int gold) GetMoneyValue() => (0, _amount);

    public override string ToString() => _amount + "x Gold";

    public override char GetMapChar() => 'G';
}
