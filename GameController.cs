namespace ProjektowanieObiektowe;

public class GameController
{
    private readonly Room _room = new();

    public void Run()
    {
        char key;
        do
        {
            Drawer.Draw(_room);
            key = Console.ReadKey(true).KeyChar;
            switch (key)
            {
                case 'w': case 'a': case 's': case 'd':
                    if(!_room.PlayerMove(key))
                        Drawer.UpdateMessage("You can't make that move!");
                    break;
            }
        } while (key != '`');
    }
}