namespace ProjektowanieObiektowe.MapBuilders;

[Serializable]
public class PlayerNotPlaceableException : Exception
{
    public PlayerNotPlaceableException() { }
    
    public PlayerNotPlaceableException(string message) : base(message) { }
    
    public PlayerNotPlaceableException(string message, Exception innerException)
        : base(message, innerException) { }
}