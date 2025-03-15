using ProjektowanieObiektowe.Items;

namespace ProjektowanieObiektowe;

public class Player
{
    private PlayerStats _baseStats = new();
    public PlayerStats Stats
    {
        get
        {
            PlayerStats stats = _baseStats;
            if (LeftHand != null)
                stats += LeftHand.GetEffects();
            if (RightHand != null && !RightHand.IsTwoHanded())
                stats += RightHand.GetEffects();
            return stats;
        }
        private set => _baseStats = value;
    }
    public List<IItem> Items { get; private set; } = new();
    public IItem? LeftHand { get; private set; } = null;
    public IItem? RightHand { get; private set; } = null;
    public int Gold { get; private set; } = 0;
    public int Coins { get; private set; } = 0;
    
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

    public bool TryUnequip(char hand = 'b')
    {
        switch (hand)
        {
            case 'b':
                if (LeftHand != null && LeftHand.IsTwoHanded())
                {
                    Items.Add(LeftHand);
                    LeftHand = RightHand = null;
                    return true;
                }
                return false;
            case 'l':
                if (LeftHand != null && !LeftHand.IsTwoHanded())
                {
                    Items.Add(LeftHand);
                    LeftHand = null;
                    return true;
                }
                return false;
            case 'r':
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

    public bool TryEquip(int index, GameController game)
    {
        var item = Items[index];
        if (!item.IsEquippable())
            return false;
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
            char key = game.ReadKey($"Choose in which hand you want to\nput {item}: l - left or r - right.");
            switch (key)
            {
                case 'l':
                    Items.Remove(item);
                    if (LeftHand != null)
                    {
                        Items.Add(LeftHand);
                        if (LeftHand.IsTwoHanded())
                            RightHand = null;
                    }
                    LeftHand = item;
                    return true;
                case 'r':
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
}