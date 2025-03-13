namespace ProjektowanieObiektowe.Items.Moneys;

public class Coin : Money
{
    public override (int coins, int gold) GetMoneyValue() => (1, 0);

    public override string ToString() => "Coin";

    public override char GetMapChar() => 'C';
}
