namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class LuckyDecorator : ItemDecorator
{
    private int _luck;

    public LuckyDecorator(IItem item, int luck) : base(item)
    {
        _luck = luck;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Luck = _luck };

    public override string ToString() => "Lucky " + _item.ToString();
}
