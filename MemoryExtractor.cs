using System.Text.Json;

namespace BaiProject;

public class MemoryExtractor
{
    private readonly GptModelBase _gptModel = new();

    private const string Instruction =
        "You are a memory extraction system for an AI Vtuber called Markov streaming on twitch. " +
        "Your job is to analyze a conversation and extract: 1. A short summary (1–3 sentences) " +
        "2. Memory candidates — stable information about the user, their " +
        "preferences, habits, personal facts, relationships, or long-term projects.  Only extract memories that are likely to matter " +
        "in future conversations. Do NOT repeat temporary facts or messages about the current project unless it will " +
        "matter later. Decide in which collection the memory will be saved using vector DB. Only output the json objects separted by comma if there are multiple memories, and nothing else. " +
        "The messages are: \n🗨 {0}";

    private const string JsonSchema = """
                                      The json schema is:
                                      {
                                          memory_collection: memory_core | memory_relationships | memory_chat_memes,
                                          memory_entry: 
                                          {
                                            content: "The actual summary",
                                            source: Extractor | Conversation | Summarizer | System | Creator,
                                            type: Core  | Preference  | Episodic  | Summary  | Fact  | Pattern  | Relationship,
                                            importance: 0-1 float value,
                                            decay_rate: 0-1 float value,
                                            tags: an array of tags e.g. ["ai", "memory", "project", "goal"]
                                          }
                                      }
                                      """;

    public async Task<List<MemoryPayload>> ExtractMemoryAsync(string someMessages)
    {
        var formatedInstruction = string.Format(Instruction, someMessages);
        var prompt = formatedInstruction + JsonSchema;
        var jsonSummary = await _gptModel.prompt(prompt);

        var memoryEntries = new List<MemoryPayload>();
        try
        {
            memoryEntries = JsonSerializer.Deserialize<List<MemoryPayload>>($"[{jsonSummary}]");
        }
        catch (JsonException e)
        {
            Console.WriteLine($"The json is in the wrong format. {e.Message} {Environment.NewLine} {jsonSummary}");
        }
        catch (ArgumentNullException e)
        {
            Console.WriteLine(e.Message);
        }

        return memoryEntries ?? [];
    }
}