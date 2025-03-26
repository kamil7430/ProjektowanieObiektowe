using System.Text;

namespace ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

public class ManualBuilder : IBuilder<string>
{
    private bool _movement = false;
    private bool _items = false;
    private bool _weapons = false;
    private bool _elixirs = false;
    private bool _enemies = false;

    public void BuildEmptyDungeon() => _movement = true;

    public void BuildFilledDungeon() => _movement = true;

    public void AddPaths() { }

    public void AddChambers() { }

    public void AddMainChamber() { }

    public void AddItems() => _items = true;

    public void AddWeapons() => (_items, _weapons) = (true, true);

    public void AddModifiedWeapons() => (_items, _weapons) = (true, true);

    public void AddElixirs() => (_items, _elixirs) = (true, true);

    public void AddEnemies() => _enemies = true;

    public string GetResult()
    {
        StringBuilder builder = new();
        builder.Append("### Welcome to Dungeons! ###\n");
        if (_movement) builder.Append("You can move with WASD keys!\n");
        if (_items) builder.Append("In the dungeon there are some items you can pick up (E),\ndrop (Q), equip (H) and unequip (J).\n");
        if (_weapons) builder.Append("Be aware of enemies! If you meet one,\nyou can attack them with (?) key.\n");
        if (_elixirs) builder.Append("You can also find some elixirs lying on the floor.\nIf you want to drink it, press (?) key.\n");
        if (_enemies) builder.Append("To examine an enemy, click (?).\n");
        builder.Append("You can quit the game with (`) key.\nPress any key to start the game!\n");
        return builder.ToString();
    }
}
