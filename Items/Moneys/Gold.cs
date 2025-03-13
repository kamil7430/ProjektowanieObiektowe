namespace ProjektowanieObiektowe.Items.Moneys;

public class Gold : Money
{
    public override (int coins, int gold) GetMoneyValue() => (0, 1);

    public override string ToString() => "Gold";

    public override char GetMapChar() => 'G';
}
