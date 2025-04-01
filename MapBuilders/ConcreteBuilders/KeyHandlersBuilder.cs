using ProjektowanieObiektowe.KeyHandlers;
using ProjektowanieObiektowe.KeyHandlers.ConcreteHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

public class KeyHandlersBuilder : IBuilder<IKeyHandler>
{
    private bool _movement = false;
    private bool _items = false;
    private bool _weapons = false;
    private bool _elixirs = false;
    private bool _enemies = false;
    private readonly Drawer _drawer;
    private readonly Player _player;
    private readonly Room _room;
    private readonly EventHandler _markExitDelegate;
    private readonly KeyMappings _keyMappings;

    public KeyHandlersBuilder(Drawer drawer, Player player, Room room, EventHandler markExitDelegate, 
        KeyMappings? keyMappings = null)
    {
        _drawer = drawer;
        _player = player;
        _room = room;
        _markExitDelegate = markExitDelegate;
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

    public IKeyHandler GetResult()
    {
        IKeyHandler prev = new DefaultKeyHandler();
        prev = new ExitKeyHandler(prev, _drawer, _player, _room, _keyMappings);
        ((ExitKeyHandler)prev).PlayerExited += _markExitDelegate;
        if (_enemies) ;
        if (_elixirs)
        {
            prev = new DrinkElixirKeyHandler(prev, _drawer, _player, _room, _keyMappings);
        }
        if (_weapons) ;
        if (_items)
        {
            prev = new DropAllKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new DropKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new UnequipKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new PickUpKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new EquipKeyHandler(prev, _drawer, _player, _room, _keyMappings);
        }
        if (_movement)
        {
            prev = new MoveWestKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new MoveSouthKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new MoveEastKeyHandler(prev, _drawer, _player, _room, _keyMappings);
            prev = new MoveNorthKeyHandler(prev, _drawer, _player, _room, _keyMappings);
        }
        return prev;
    }
}
