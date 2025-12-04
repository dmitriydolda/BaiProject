using System.Text;
using BaiProject.resources;
using Microsoft.CognitiveServices.Speech;

namespace BaiProject;

public class Conversation
{
    private readonly string _subscriptionKey = Environment.GetEnvironmentVariable("AZURE_KEY") ?? "";
    private readonly MemoryExtractor _memoryExtractor = new();
    private readonly MemoryRepository _memoryRepository = new();
    private readonly Embedder _embedder = new();
    private const string Region = "eastus";
    private const string TtsEndpoint = $"wss://{Region}.tts.speech.microsoft.com/cognitiveservices/websocket/v2";

    public async Task StartConversation()
    {
        var model = new LanguageModel();
        var transcriber = new RealtimeTranscriber();

        var speechConfig = SpeechConfig.FromEndpoint(new Uri(TtsEndpoint), _subscriptionKey);
        speechConfig.SpeechSynthesisVoiceName = "en-US-DavisMultilingualNeural";

        var conversation = new List<string>();

        var speechSynthesizer = new SpeechSynthesizer(speechConfig);
        model.SentenceCompleted += async sentence =>
        {
            conversation.Add($"Markov: {sentence}");
            await speechSynthesizer.SpeakTextAsync(sentence);
        };
        transcriber.OnTranscriptReceived += async transcript =>
        {
            conversation.Add($"Creator: {transcript}");
            var memory = await AppendRelevantMemory(transcript);
            await model.SendMessage($"{transcript} {Environment.NewLine} Relevant memory: {memory}");
        };

        var chatTask = Task.Run(() => model.StartChat());
        var transcriberTask = Task.Run(() => transcriber.StartTranscribing());
        var extractorTask = Task.Run(async () =>
        {
            while (true)
            {
                Console.WriteLine("🧠Running memory extractor...");
                await Task.Delay(30000);
                await ExtractMemory(conversation);
            }
        });


        await Task.WhenAll(chatTask, transcriberTask, extractorTask);
    }

    private async Task<string> AppendRelevantMemory(string transcript)
    {
        var embed = await _embedder.Embed(transcript);
        var memoryEntries = await _memoryRepository.SearchAsync(embed.ToArray());

        var memoryResult = new StringBuilder();
        foreach (var memoryEntry in memoryEntries)
        {
            memoryResult.Append(memoryEntry.Content);
        }

        return memoryResult.ToString();
    }

    private async Task ExtractMemory(List<string> conversationList)
    {
        var conversation = new StringBuilder();
        foreach (var sentence in conversationList)
        {
            conversation.AppendLine(sentence);
        }

        conversationList.Clear();

        var extractMemories = await _memoryExtractor.ExtractMemoryAsync(conversation.ToString());

        foreach (var extractedMemory in extractMemories)
        {
            var embed = await _embedder.Embed(extractedMemory.MemoryEntry.Content);
            await _memoryRepository.InsertMemoryAsync(embed.ToArray(), extractedMemory);
        }
    }
}