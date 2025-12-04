using System.Text.Json.Serialization;
using BaiProject.resources;

namespace BaiProject;

public class MemoryPayload(MemoryEntry memoryEntry, string collection)
{
    public static List<string> CollectionNames { get; } = ["memory_core", "memory_relationships", "memory_chat_memes"];

    [JsonPropertyName("memory_collection")] public string Collection { get; set; } = CollectionNames.Contains(collection) ? collection : CollectionNames[0];

    [JsonPropertyName("memory_entry")] public MemoryEntry MemoryEntry { get; set; } = memoryEntry;
}