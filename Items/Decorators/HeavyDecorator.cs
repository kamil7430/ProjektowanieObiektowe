namespace ProjektowanieObiektowe.Items.Decorators;

public class HeavyDecorator : Decorator
{
    public HeavyDecorator(IItem item) : base(item) { }

    public override int Attack() => _item.Attack() * 2;

    public override float GetWeight() => _item.GetWeight() * 3;

    public override bool IsTwoHanded() => true;

    public override string ToString() => "Heavy " + _item.ToString();
}