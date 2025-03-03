namespace ProjektowanieObiektowe.Items.Decorators.StatsDecorators;

public class LuckyDecorator : Decorator
{
    public LuckyDecorator(IItem item) : base(item) { }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Luck = 5 };

    public override string ToString() => "Lucky " + _item.ToString();
}
