using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProjektowanieObiektowe;

public class TwoDimensionalArrayJsonConverter<T> : JsonConverter<T[,]>
{
    public override void Write(Utf8JsonWriter writer, T[,] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        for (int i = 0; i < value.GetLength(0); i++)
        {
            writer.WriteStartArray();
            for (int j = 0; j < value.GetLength(1); j++)
            {
                writer.WriteStringValue(JsonSerializer.Serialize(value[i, j]));
            }
            writer.WriteEndArray();
        }
        writer.WriteEndArray();
    }

    public override T[,]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var jsonDoc = JsonDocument.ParseValue(ref reader);
        var rowLength = jsonDoc.RootElement.GetArrayLength();
        var columnLength = jsonDoc.RootElement.EnumerateArray().First().GetArrayLength();
        T[,] grid = new T[rowLength, columnLength];
        int row = 0;
        foreach (var array in jsonDoc.RootElement.EnumerateArray())
        {
            int column = 0;
            foreach (var element in array.EnumerateArray())
            {
                grid[row, column] = JsonSerializer.Deserialize<T>(element.GetString());
                column++;
            }
            row++;
        }
        return grid;
    }
}
