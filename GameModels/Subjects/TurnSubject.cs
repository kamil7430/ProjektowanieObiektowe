using ProjektowanieObiektowe.GameModels;

namespace ProjektowanieObiektowe.GameModels.Subjects;

public class TurnSubject
{
    private readonly List<ITurnObserver> _observers = new();

    public void Attach(ITurnObserver turnObserver) => _observers.Add(turnObserver);

    public void Detach(ITurnObserver turnObserver) => _observers.Remove(turnObserver);

    public void Notify(int turn)
    {
        foreach (var observer in _observers)
            observer.Update(turn);
    }
}