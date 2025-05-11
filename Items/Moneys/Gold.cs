using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Moneys;

public class Gold : Money
{
    public Gold() : base(-1) { }

    [JsonConstructor]
    public Gold(int _amount = -1) : base(_amount) { }
    
    public override (int coins, int gold) GetMoneyValue() => (0, _amount);

    public override string ToString() => _amount + "x Gold";

    public override char GetMapChar() => 'G';
}
