using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.Enemies.Behaviours;

public abstract class BaseEnemyBehaviour : IEnemyBehaviour
{
    protected IEnemy _entity;
    protected bool _disposed;
    
    protected BaseEnemyBehaviour(IEnemy entity)
    {
        _entity = entity;
        _disposed = false;
        //GameModel.GetInstance().TurnSubject.AttachNonserializable(this);
    }
    
    public void Update(int turn) 
        => Behave();

    public abstract void Behave();
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
                GameModel.GetInstance().TurnSubject.DetachNonserializable(this); 
            _disposed = true;
        }
    }
    
    protected void CheckIfDisposed() 
        => ObjectDisposedException.ThrowIf(_disposed, this);

    ~BaseEnemyBehaviour() => Dispose(false);
}