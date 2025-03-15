namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class QuickfingersDecorator : ItemDecorator
{
    private int _agility;

    public QuickfingersDecorator(IItem item, int agility) : base(item)
    {
        _agility = agility;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Agility = _agility };

    public override string ToString() => "QuickFinger's " + _item.ToString();
}