using ProjektowanieObiektowe.Effects;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.Items;
using System.Text.Json.Serialization;

namespace ProjektowanieObiektowe;

public class Player
{
    [JsonIgnore]
    private ObsoleteGameController _clientGameController;
    [JsonInclude]
    private PlayerStats _baseStats = new()
    {
        Strength = 15,
        Agility = 10,
        Health = 50,
        Luck = 5,
        Aggression = 0,
        Wisdom = 10
    };
    [JsonIgnore]
    public PlayerStats Stats
    {
        get
        {
            PlayerStats stats = new(_baseStats);
            if (LeftHand != null)
                stats += LeftHand.GetEffects();
            if (RightHand != null && !RightHand.IsTwoHanded())
                stats += RightHand.GetEffects();
            List<IElixirEffect> toRemove = [];
            foreach (var elixirEffect in ElixirEffects)
            {
                var elix = elixirEffect.GetEffects();
                if (elix == null)
                    toRemove.Add(elixirEffect);
                else
                    stats += elix.Value;
            }
            foreach (var elixirEffect in toRemove)
            {
                elixirEffect.Dispose();
                ElixirEffects.Remove(elixirEffect);
            }
            return stats;
        }
        set => _baseStats = value;
    }
    [JsonInclude]
    public List<IItem> Items { get; private set; } = new();
    [JsonInclude]
    public IItem? LeftHand { get; private set; } = null;
    [JsonInclude]
    public IItem? RightHand { get; private set; } = null;
    [JsonInclude]
    public int Gold { get; private set; } = 0;
    [JsonInclude]
    public int Coins { get; private set; } = 0;
    [JsonInclude]
    public List<IElixirEffect> ElixirEffects { get; private set; } = new();
    [JsonInclude]
    public (int x, int y) PlayerPosition { get; set; }

    [JsonConstructor]
    public Player(PlayerStats _baseStats, List<IItem> Items, IItem? LeftHand, IItem? RightHand, 
        int Gold, int Coins, List<IElixirEffect> ElixirEffects, (int, int) PlayerPosition)
    {
        _clientGameController = new();
        this._baseStats = _baseStats;
        this.Items = Items;
        this.LeftHand = LeftHand;
        this.RightHand = RightHand;
        this.Gold = Gold;
        this.Coins = Coins;
        this.ElixirEffects = ElixirEffects;
        this.PlayerPosition = PlayerPosition;
    }

    public Player()
    {
        _clientGameController = new();
    }

    public int GetDamage()
    {
        int damage = 0;
        if (LeftHand == null)
            damage += 1; // Uderzenie pięścią zadaje minimalne obrażenia, ale jednak zadaje
        else
        {
            if (LeftHand.IsTwoHanded())
                return ((IWeapon)LeftHand).Attack(); // TODO: Zmienić gdy będziemy implementować atak
            damage += ((IWeapon)LeftHand).Attack();
        }
        if (RightHand == null)
            damage += 1;
        else
            damage += ((IWeapon)RightHand).Attack();
        return damage;
    }
    
    public void AddToInventory(IItem item)
    {
        if(item.IsMoney())
        {
            Gold += item.GetMoneyValue().gold;
            Coins += item.GetMoneyValue().coins;
        }
        else
            Items.Add(item);
    }

    public bool RemoveFromInventory(IItem item)
        => Items.Remove(item);

    public bool IsEquippableItemInInventory()
        => Items.Any(x => x.IsEquippable());

    public bool TryUnequip(ConsoleKey hand = ConsoleKey.B)
    {
        switch (hand)
        {
            case ConsoleKey.B:
                if (LeftHand != null && LeftHand.IsTwoHanded())
                {
                    Items.Add(LeftHand);
                    LeftHand = RightHand = null;
                    return true;
                }
                return false;
            case ConsoleKey.L:
                if (LeftHand != null && !LeftHand.IsTwoHanded())
                {
                    Items.Add(LeftHand);
                    LeftHand = null;
                    return true;
                }
                return false;
            case ConsoleKey.R:
                if (RightHand != null && !RightHand.IsTwoHanded())
                {
                    Items.Add(RightHand);
                    RightHand = null;
                    return true;
                }
                return false;
            default:
                return false;
        }
    }

    public bool TryEquip(int index, ConsoleKey key)
    {
        var item = Items[index];
        if (item.IsTwoHanded())
        {
            Items.Remove(item);
            if (LeftHand != null)
            {
                Items.Add(LeftHand);
                if (!LeftHand.IsTwoHanded() && RightHand != null)
                    Items.Add(RightHand);
            }
            else if (RightHand != null)
            {
                Items.Add(RightHand);
            }
            LeftHand = RightHand = item;
            return true;
        }
        else
        {
            switch (key)
            {
                case ConsoleKey.L:
                    Items.Remove(item);
                    if (LeftHand != null)
                    {
                        Items.Add(LeftHand);
                        if (LeftHand.IsTwoHanded())
                            RightHand = null;
                    }
                    LeftHand = item;
                    return true;
                case ConsoleKey.R:
                    Items.Remove(item);
                    if (RightHand != null)
                    {
                        Items.Add(RightHand);
                        if (RightHand.IsTwoHanded())
                            LeftHand = null;
                    }
                    RightHand = item;
                    return true;
                default:
                    throw new FormatException();
            }
        }
    }

    public void AddElixirEffect(IElixirEffect effect)
    {
        if (effect.IsAntidoteEffect())
        {
            while (ElixirEffects.Count > 0)
            {
                ElixirEffects[0].Dispose();
                ElixirEffects.RemoveAt(0);
            }
            return;
        }
        _baseStats += effect.GetPermanentEffects();
        ElixirEffects.Add(effect);
    }

    public void Die()
    {
        _clientGameController.Exited = true;
    }
}