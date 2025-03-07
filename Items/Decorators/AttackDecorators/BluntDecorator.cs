namespace ProjektowanieObiektowe.Items.Decorators.AttackDecorators;

public class BluntDecorator : Decorator
{
    public BluntDecorator(IItem item) : base(item) { }

    public override int Attack() => (int)Math.Ceiling((double)_item.Attack() / 2);

    public override string ToString() => "Blunt " + _item.ToString();
}