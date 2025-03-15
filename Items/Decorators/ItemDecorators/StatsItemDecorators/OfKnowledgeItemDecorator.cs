namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class OfKnowledgeItemDecorator : ItemDecorator
{
    private int _wisdom;

    public OfKnowledgeItemDecorator(IItem item) : base(item)
    {
        _wisdom = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }
    
    public OfKnowledgeItemDecorator(IItem item, int wisdom) : base(item)
    {
        _wisdom = wisdom;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Wisdom = _wisdom };

    public override string ToString() => _item.ToString() + " of Knowledge";
}