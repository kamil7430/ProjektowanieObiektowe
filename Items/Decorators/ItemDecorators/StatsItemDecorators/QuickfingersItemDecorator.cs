using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.Items.Decorators.ItemDecorators.StatsItemDecorators;

public class QuickfingersItemDecorator : ItemDecorator
{
    [JsonInclude]
    private int _agility;

    public QuickfingersItemDecorator(IItem item) : base(item)
    {
        _agility = Random.Shared.Next(MAX_RANDOM_ATTRIBUTE_EXCL);
    }
    
    public QuickfingersItemDecorator(IItem _item, int _agility) : base(_item)
    {
        this._agility = _agility;
    }

    public override PlayerStats GetEffects()
        => _item.GetEffects() + new PlayerStats { Agility = _agility };

    public override string ToString() => "Quickfinger's " + _item.ToString();
}