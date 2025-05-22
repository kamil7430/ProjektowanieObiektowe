using ProjektowanieObiektowe.GameModels;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe.GameModels.Subjects;

public class TurnSubject
{
    [JsonInclude]
    private readonly List<ITurnObserver> _serializableObservers;
    [JsonIgnore]
    private readonly List<ITurnObserver> _nonserializableObservers;

    [JsonConstructor]
    public TurnSubject(List<ITurnObserver>? _serializableObservers = null)
    {
        this._serializableObservers = _serializableObservers ?? [];
        _nonserializableObservers = [];
    }

    public void AttachSerializable(ITurnObserver turnObserver) => _serializableObservers.Add(turnObserver);
    
    public void AttachNonserializable(ITurnObserver turnObserver) => _nonserializableObservers.Add(turnObserver);

    public void DetachSerializable(ITurnObserver turnObserver) => _serializableObservers.Remove(turnObserver);
    
    public void DetachNonserializable(ITurnObserver turnObserver) => _nonserializableObservers.Remove(turnObserver);

    public void Notify(int turn)
    {
        foreach (var observer in _serializableObservers)
            observer.Update(turn);
        foreach (var observer in _nonserializableObservers)
            observer.Update(turn);
    }
}