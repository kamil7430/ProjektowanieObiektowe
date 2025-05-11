using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class LuckyItemDecorator : ItemDecorator
{
    [JsonInclude]
    private int _luck;

    public LuckyItemDecorator(IItem item) : base(item)
    {
        _luck = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }

    [JsonConstructor]
    public LuckyItemDecorator(IItem _item, int _luck) : base(_item)
    {
        this._luck = _luck;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Luck = _luck };

    public override string ToString() => "Lucky " + _item.ToString();
}
