namespace ProjektowanieObiektowe.Items.Decorators.AttackDecorators;

public class SharpDecorator : Decorator
{
    public SharpDecorator(IItem item) : base(item) { }

    public override int Attack() => _item.Attack() + 5;
    

    public override string ToString() => "Sharp " + _item.ToString();
}
