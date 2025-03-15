namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class QuickfingersItemDecorator : ItemDecorator
{
    private int _agility;

    public QuickfingersItemDecorator(IItem item) : base(item)
    {
        _agility = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }
    
    public QuickfingersItemDecorator(IItem item, int agility) : base(item)
    {
        _agility = agility;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Agility = _agility };

    public override string ToString() => "Quickfinger's " + _item.ToString();
}