using System.Collections;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace BaiProject;

#pragma warning disable OPENAI002
#pragma warning disable SCME0001 // Type is for evaluation purposes only and is subject to change or removal in future updates.

public class LanguageModel
{
    private const string OpenApiKey =
        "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";

    private const string GptModel = "gpt-realtime-mini";

    private ClientWebSocket? _ws;

    private List<string> _itemIds = new();

    public event Action<string> SentenceCompleted;

    public async Task StartChat()
    {
        var uri = new Uri($"wss://api.openai.com/v1/realtime?model={GptModel}");
        _ws = new ClientWebSocket();
        _ws.Options.SetRequestHeader("Authorization", $"Bearer {OpenApiKey}");

        Console.WriteLine("Connecting...");
        await _ws.ConnectAsync(uri, CancellationToken.None);
        Console.WriteLine("✅ Connected");

        // 1️⃣ Setup the assistant "persona"
        await Send(new
        {
            type = "session.update",
            session = new
            {
                type = "realtime",
                instructions = "You are an energetic AI VTuber called MarkovBaj. " +
                               "You speak like a Twitch streamer, use some memes, " +
                               "you are very cynical, hate everything new, have low energy, but at the same time " +
                               "are very entertaining using dark humor. Also you have a disliking for anime and weebs."
            }
        });

        // 2️⃣ Start listening in background
        _ = Task.Run(ListenLoop);

        Console.WriteLine("\n💬 Start chatting! Type 'exit' to quit.\n");

        // 3️⃣ Chat loop
        while (_ws.State == WebSocketState.Open)
        {
        }

        Console.WriteLine("👋 Closing chat...");
        await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", CancellationToken.None);
    }

    private async Task Send(object obj)
    {
        var json = JsonSerializer.Serialize(obj);
        await _ws!.SendAsync(
            Encoding.UTF8.GetBytes(json),
            WebSocketMessageType.Text,
            true,
            CancellationToken.None
        );
    }

    private async Task ListenLoop()
    {
        var buffer = new byte[1024 * 32];

        var completeSentence = new StringBuilder();
        while (_ws?.State == WebSocketState.Open)
        {
            var result = await _ws.ReceiveAsync(buffer, CancellationToken.None);
            if (result.MessageType == WebSocketMessageType.Close) break;

            var text = Encoding.UTF8.GetString(buffer, 0, result.Count);
            var root = JsonDocument.Parse(text).RootElement;

            var type = root.GetProperty("type").GetString();


            switch (type)
            {
                case "response.output_text.delta":
                    var delta = root.GetProperty("delta").GetString();
                    completeSentence.Append(delta);

                    break;

                case "response.done":
                    Console.WriteLine(completeSentence.ToString());
                    SentenceCompleted?.Invoke(completeSentence.ToString());
                    completeSentence.Clear();
                    break;

                case "conversation.item.added":
                    var itemId = root.GetProperty("item").GetProperty("id").ToString();
                    _itemIds.Add(itemId);
                    break;

                default:
                    // Debug dump of other events
                    // Console.WriteLine($"[debug] {text}");
                    break;
            }
        }
    }

    public async Task SendMessage(string transcript)
    {
        Console.WriteLine($"📩 Sending transcript: {transcript}");

        if ("exit".Equals(transcript))
        {
            _ws?.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", CancellationToken.None);
            _ws?.Dispose();
        }

        var o = new ArrayList();
        _itemIds.ForEach(s => o.Add(new { type = "item_reference", id = s }));
        o.Add(new
        {
            type = "message",
            role = "user",
            content = new[]
            {
                new { type = "input_text", text = transcript }
            }
        });

        await Send(new
        {
            type = "conversation.item.create",
            item = new
            {
                type = "message",
                role = "user",
                content = new[]
                {
                    new
                    {
                        type = "input_text",
                        text = transcript
                    }
                }
            }
        });

        await Send(new
        {
            type = "response.create",
            response = new
            {
                conversation = "auto",
                input = o,
                output_modalities = new[] { "text" }
            }
        });
    }
}