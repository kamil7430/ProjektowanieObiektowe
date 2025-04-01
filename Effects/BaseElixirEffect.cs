using ProjektowanieObiektowe.GameControllers;

namespace ProjektowanieObiektowe.Effects;

public abstract class BaseElixirEffect : IElixirEffect
{
    protected PlayerStats _stats;
    protected PlayerStats _duration;
    protected int _start;
    protected bool _active;
    protected string _potionName;
    
    protected BaseElixirEffect(PlayerStats stats, PlayerStats duration, string name)
    {
        _stats = stats;
        _duration = duration;
        _start = GameController.Turn;
        _active = true;
        _potionName = name;
        GameController.TurnSubject.Attach(this);
    }

    ~BaseElixirEffect()
    {
        GameController.TurnSubject.Detach(this);
    }

    public abstract PlayerStats? GetEffects();
    
    public abstract void Update(int turn);
}