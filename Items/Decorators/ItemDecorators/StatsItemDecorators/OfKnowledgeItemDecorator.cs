using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class OfKnowledgeItemDecorator : ItemDecorator
{
    [JsonInclude]
    private int _wisdom;

    public OfKnowledgeItemDecorator(IItem item) : base(item)
    {
        _wisdom = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    [JsonConstructor]
    public OfKnowledgeItemDecorator(IItem _item, int _wisdom) : base(_item)
    {
        this._wisdom = _wisdom;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Wisdom = _wisdom };

    public override string ToString() => _item.ToString() + " of Knowledge";
}