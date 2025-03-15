namespace ProjektowanieObiektowe.MapBuilders;

[Serializable]
public class PlayerInWallException : Exception
{
    public PlayerInWallException() { }
    
    public PlayerInWallException(string message) : base(message) { }
    
    public PlayerInWallException(string message, Exception innerException)
        : base(message, innerException) { }
}