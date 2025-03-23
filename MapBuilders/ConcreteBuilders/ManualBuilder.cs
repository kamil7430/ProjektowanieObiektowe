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
        if (_movement) builder.Append("WASD - move, ");
        if (_items) builder.Append("E - pick up item, Q - drop item, H - equip item,\nJ - unequip item, ");
        if (_weapons) builder.Append("? - attack, ");
        if (_elixirs) builder.Append("? - drink elixir, ");
        if (_enemies) builder.Append("? - examine enemy, ");
        builder.Append("` - quit game");
        return builder.ToString();
    }
}