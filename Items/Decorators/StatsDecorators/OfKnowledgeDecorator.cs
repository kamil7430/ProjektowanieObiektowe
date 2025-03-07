namespace ProjektowanieObiektowe.Items.Decorators.StatsDecorators;

public class OfKnowledgeDecorator : Decorator
{
    private int _wisdom;

    public OfKnowledgeDecorator(IItem item, int wisdom) : base(item)
    {
        _wisdom = wisdom;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Wisdom = _wisdom };

    public override string ToString() => _item.ToString() + " of Knowledge";
}