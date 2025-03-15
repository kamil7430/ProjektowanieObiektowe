namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class LuckyItemDecorator : ItemDecorator
{
    private int _luck;

    public LuckyItemDecorator(IItem item) : base(item)
    {
        _luck = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }
    
    public LuckyItemDecorator(IItem item, int luck) : base(item)
    {
        _luck = luck;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Luck = _luck };

    public override string ToString() => "Lucky " + _item.ToString();
}
