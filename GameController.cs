namespace ProjektowanieObiektowe;

public class GameController
{
    private readonly Room _room = new();
    private Player _player = new();

    public void Run()
    {
        char key;
        do
        {
            Drawer.Draw(_room, _player);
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