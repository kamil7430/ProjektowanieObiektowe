using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Moneys;

public class Coin : Money
{
    public Coin() : base(-1) { }

    [JsonConstructor]
    public Coin(int _amount = -1) : base(_amount) { }
    
    public override (int coins, int gold) GetMoneyValue() => (_amount, 0);

    public override string ToString() => _amount + "x Coin";

    public override char GetMapChar() => 'C';
}
