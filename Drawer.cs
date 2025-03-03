using System.Text;

namespace ProjektowanieObiektowe;

public static class Drawer
{
    private static StringBuilder _builder = new();

    public static void UpdateMessage(string message) => _builder.Append(message + '\n');
    
    public static void Draw(Room room)
    {
        Console.Clear();
        foreach(var napis in room.GetMapRows())
            Console.WriteLine(napis);
        Console.WriteLine(_builder.ToString());
        foreach(var item in room.GetItemsNearPlayer())
            Console.WriteLine(item.ToString());
        _builder.Clear();
    }
}