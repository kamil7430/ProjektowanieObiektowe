using System.Text;
using ProjektowanieObiektowe.GameControllers;
using ProjektowanieObiektowe.GameModels;
using ProjektowanieObiektowe.MapBuilders;
using ProjektowanieObiektowe.MapBuilders.ConcreteBuilders;

namespace ProjektowanieObiektowe;

public sealed class GameView
{
    private int _belowKeyLegend = 3;
    private int _secondColumn;
    private int _belowMap;
    private readonly StringBuilder _builder = new();
    private readonly string _keyLegend = Director.Construct(new LegendBuilder());
    private static GameView? _instance;

    private GameView() { }

    public static GameView GetInstance()
    {
        _instance ??= new();
        return _instance;
    }
    
    public void UpdateMessage(string message) 
        => _builder.Append(message + '\n');

    public void ClearMessages()
        => _builder.Clear();

    public void DrawManual()
    {
        Console.Clear();
        Console.Write(Director.Construct(new ManualBuilder()));
    }

    public void DrawGame(int id)
    {
        Room room = GameModel.GetInstance().Room;
        Player player = GameModel.GetInstance().Room.Players[id];
        _secondColumn = room.Width + 2;
        _belowMap = _belowKeyLegend + room.Height + 1;
        Console.Clear();
        Console.WriteLine(_keyLegend);
        Console.SetCursorPosition(0, _belowKeyLegend);
        foreach (var row in room.GetMapRows())
            Console.WriteLine(row);
        Console.SetCursorPosition(_secondColumn, _belowKeyLegend);
        foreach (var row in GetSecondColumnByRows(room, id))
        {
            Console.Write(row);
            Console.SetCursorPosition(_secondColumn, Console.CursorTop + 1);
        }
        Console.SetCursorPosition(0, _belowMap);
        Console.Write(_builder.ToString());
    }

    private IEnumerable<string> GetSecondColumnByRows(Room room, int id)
    {
        Player player = GameModel.GetInstance().Room.Players[id];
        yield return $"Turn: {GameModel.GetInstance().Turn:D4}";
        yield return $"Now moves: {GameModel.GetInstance().GetCurrentPlayerNumber()} " +
            (GameModel.GetInstance().CurrentTurnPlayerId == id ? "(It's your turn!)" : "");
        yield return "";
        yield return "### Player stats ###";
        yield return "Strength: " + player.Stats.Strength;
        yield return "Agility: " + player.Stats.Agility;
        yield return "Health: " + player.Stats.Health;
        yield return "Luck: " + player.Stats.Luck;
        yield return "Aggression: " + player.Stats.Aggression;
        yield return "Wisdom: " + player.Stats.Wisdom;
        yield return "";
        yield return "### Money ###";
        yield return "Gold: " + player.Gold;
        yield return "Coins: " + player.Coins;
        yield return "";
        yield return "### Items in use ###";
        yield return "Left hand: " + (player.LeftHand == null ? "None" : player.LeftHand.ToString());
        yield return "Right hand: " + (player.RightHand == null ? "None" : player.RightHand.ToString());
        yield return "Damage: " + player.GetDamage();
        yield return "";
        yield return "### Player's equipment ###";
        if (player.Items.Count == 0)
            yield return "None";
        else
        {
            int i = 0;
            foreach (var item in player.Items)
            {
                yield return i + ". " + item.ToString();
                i++;
            }
        }
        var elixirEffects = player.ElixirEffects;
        if (elixirEffects.Count > 0)
        {
            yield return "";
            yield return "### Active elixir effects ###";
            int i = 0;
            foreach (var effect in elixirEffects)
            {
                yield return i + ". " + effect.ToString();
                i++;
            }
        }
        var nearItems = room.GetItemsNearPlayer(id).ToList();
        if (nearItems.Count > 0)
        {
            yield return "";
            yield return "### Items lying on the floor ###";
            int i = 0;
            foreach (var item in nearItems)
            {
                yield return i + ". " + item.ToString();
                i++;
            }
        }
        var nearEnemies = room.GetEnemiesNearPlayer(id).ToList();
        if (nearEnemies.Count > 0)
        {
            yield return "";
            yield return "### Near enemies ###";
            foreach (var enemy in nearEnemies)
                yield return enemy.relativePosition + ": " + enemy.enemy.ToString();
        }
        yield break;
    }
}