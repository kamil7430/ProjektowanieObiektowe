using System.Text;
using ProjektowanieObiektowe.KeyHandlers;

namespace ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

public class LegendBuilder : IBuilder<string>
{
    private bool _movement = false;
    private bool _items = false;
    private bool _weapons = false;
    private bool _elixirs = false;
    private bool _enemies = false;
    private KeyMappings _keyMappings;

    public LegendBuilder(KeyMappings? keyMappings = null)
    {
        _keyMappings = keyMappings ?? new();
    }
    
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
        if (_movement) builder.Append($"{_keyMappings.MoveNorthKey}{_keyMappings.MoveWestKey}{_keyMappings.MoveSouthKey}{_keyMappings.MoveEastKey} - move, ");
        if (_items) builder.Append($"{_keyMappings.PickUpKey} - pick up item, {_keyMappings.DropKey} - drop item, {_keyMappings.DropAllKey} - drop all items, {_keyMappings.EquipKey} - equip item,\n{_keyMappings.UnequipKey} - unequip item, ");
        if (_weapons) builder.Append($"{_keyMappings.AttackKey} - attack, ");
        if (_elixirs) builder.Append($"{_keyMappings.DrinkElixirKey} - drink elixir, ");
        if (_enemies) builder.Append("? - examine enemy, ");
        builder.Append($"{_keyMappings.ExitKey} - quit game");
        return builder.ToString();
    }
}