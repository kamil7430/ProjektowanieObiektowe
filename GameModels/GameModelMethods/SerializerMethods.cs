using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe.GameModels;

public sealed partial class GameModel
{
    [JsonIgnore]
    private JsonSerializerOptions _jsonSerializerOptions = new()
    {
        Converters = { new TwoDimensionalArrayJsonConverter<Tile>() },
        IncludeFields = true
    };

    public byte[] Serialize()
        => JsonSerializer.SerializeToUtf8Bytes(this, _jsonSerializerOptions);

    public void Deserialize(string json)
    {
        var model = JsonSerializer.Deserialize<GameModel>(json, _jsonSerializerOptions) 
            ?? throw new JsonException();
        Turn = model.Turn;
        Room = model.Room;
        TurnSubject = model.TurnSubject;
    }
}
