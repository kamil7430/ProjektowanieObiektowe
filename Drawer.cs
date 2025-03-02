namespace ProjektowanieObiektowe;

public static class Drawer
{
    private static string _message = "";

    public static void UpdateMessage(string message) => _message = message;
    
    public static void Draw(Room room)
    {
        Console.Clear();
        foreach(var napis in room.GetMapRows())
            Console.WriteLine(napis);
        Console.WriteLine(_message);
        _message = "";
    }
}