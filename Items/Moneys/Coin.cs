namespace ProjektowanieObiektowe.Items.Moneys;

public class Coin : Money
{
    public Coin() : base(-1) { }
    
    public Coin(int amount = -1) : base(amount) { }
    
    public override (int coins, int gold) GetMoneyValue() => (_amount, 0);

    public override string ToString() => _amount + "x Coin";

    public override char GetMapChar() => 'C';
}
