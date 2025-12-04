using System.Text.Json;
using System.Text.Json.Serialization;
using Google.Protobuf.Collections;
using Qdrant.Client.Grpc;

namespace BaiProject.resources;

public class MemoryEntry
{
    [JsonPropertyName("id")] public string Id { get; set; } = null!;

    [JsonPropertyName("content")] public string Content { get; set; } = null!;

    [JsonPropertyName("type")]
    [JsonConverter(typeof(LowercaseEnumConverter))]
    public MemoryType Type { get; set; }

    [JsonPropertyName("importance")] public double Importance { get; set; }

    [JsonPropertyName("timestamp")] public long Timestamp { get; set; }

    [JsonPropertyName("last_used")] public long LastUsed { get; set; }

    [JsonPropertyName("source")]
    [JsonConverter(typeof(LowercaseEnumConverter))]
    public MemorySource Source { get; set; }

    [JsonPropertyName("decay_rate")] public double DecayRate { get; set; }

    [JsonPropertyName("tags")] public List<string>? Tags { get; set; }

    public static MemoryEntry FromJson(string json)
    {
        var memoryEntry = new MemoryEntry();
        var document = JsonDocument.Parse(json);

        var id = document.RootElement.GetProperty(nameof(Id)).GetProperty("stringValue").GetString();
        var content = document.RootElement.GetProperty(nameof(Content)).GetProperty("stringValue").GetString();
        var type = document.RootElement.GetProperty(nameof(Type)).GetProperty("stringValue").GetString();
        var importance = document.RootElement.GetProperty(nameof(Importance)).GetProperty("stringValue").GetString();
        var timeStamp = document.RootElement.GetProperty(nameof(Timestamp)).GetProperty("stringValue").GetString();
        var lastUsed = document.RootElement.GetProperty(nameof(LastUsed)).GetProperty("stringValue").GetString();
        var memorySource = document.RootElement.GetProperty(nameof(Source)).GetProperty("stringValue").GetString();
        var decayRate = document.RootElement.GetProperty(nameof(DecayRate)).GetProperty("stringValue").GetString();
        var tags = JsonSerializer.Deserialize<List<string>>(document.RootElement.GetProperty(nameof(Tags))
            .GetProperty("stringValue").ToString());

        memoryEntry.Id = id;
        memoryEntry.Content = content;
        memoryEntry.Type = Enum.Parse<MemoryType>(type);
        memoryEntry.Importance = double.Parse(importance);
        memoryEntry.Timestamp = long.Parse(timeStamp);
        memoryEntry.LastUsed = long.Parse(lastUsed);
        memoryEntry.Source = Enum.Parse<MemorySource>(memorySource);
        memoryEntry.DecayRate = double.Parse(decayRate);
        memoryEntry.Tags = tags;

        return memoryEntry;
    }

    public static MapField<string, Value> ToMapField(MemoryEntry entry)
    {
        var map = new MapField<string, Value>();

        if (entry == null)
            return map;

        var props = typeof(MemoryEntry).GetProperties();

        foreach (var p in props)
        {
            var value = p.GetValue(entry);

            if (value == null)
                continue;

            string serialized;

            // enums → string
            if (p.PropertyType.IsEnum)
            {
                serialized = value.ToString();
            }
            // primitive types → ToString()
            else if (p.PropertyType.IsPrimitive || p.PropertyType == typeof(string) ||
                     p.PropertyType == typeof(decimal))
            {
                serialized = value.ToString();
            }
            // everything else → JSON
            else
            {
                serialized = JsonSerializer.Serialize(value);
            }

            map.Add(p.Name, serialized);
        }

        return map;
    }
}

public enum MemoryType
{
    Core,
    Preference,
    Episodic,
    Summary,
    Fact,
    Pattern,
    Relationship
}

public enum MemorySource
{
    Extractor,
    Conversation,
    Summarizer,
    System,
    Creator
}

public class LowercaseEnumConverter() : JsonStringEnumConverter(JsonNamingPolicy.CamelCase);