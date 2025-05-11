using ProjektowanieObiektowe.GameModels;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.GameModels.Subjects;

public class TurnSubject
{
    [JsonInclude]
    private readonly List<ITurnObserver> _observers;

    [JsonConstructor]
    public TurnSubject(List<ITurnObserver> _observers = null!)
    {
        this._observers = _observers ?? [];
    }

    public void Attach(ITurnObserver turnObserver) => _observers.Add(turnObserver);

    public void Detach(ITurnObserver turnObserver) => _observers.Remove(turnObserver);

    public void Notify(int turn)
    {
        foreach (var observer in _observers)
            observer.Update(turn);
    }
}