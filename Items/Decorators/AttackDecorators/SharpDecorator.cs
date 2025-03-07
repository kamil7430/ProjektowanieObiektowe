namespace ProjektowanieObiektowe.Items.Decorators.AttackDecorators;

public class SharpDecorator : Decorator
{
    private int _attack;
    
    public SharpDecorator(IItem item, int attack) : base(item)
    {
        _attack = attack;
    }

    public override int Attack() => _item.Attack() + _attack;

    public override string ToString() => "Sharp " + _item.ToString();
}
