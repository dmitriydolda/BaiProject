using System.Text;
using OpenAI.Chat;

namespace BaiProject;

public class LanguageModelImageAnalyzer
{
    private const string OpenApiKey =
        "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";

    private readonly ChatClient _client = new("gpt-4o", OpenApiKey);

    public async Task<string> Response(BinaryData base64Image)
    {
        List<ChatMessage> messages =
        [
            new UserChatMessage(
                ChatMessageContentPart.CreateTextPart("Use this screenshot from the game Hearthstone and make a victory prediction for each player in %!"),
                ChatMessageContentPart.CreateImagePart(base64Image, "image/png")),
        ];

        ChatCompletion completion = await _client.CompleteChatAsync(messages);
        var stringBuilder = new StringBuilder();
        completion.Content.ToList().ForEach(part => stringBuilder.Append(part.Text));
        return stringBuilder.ToString();
    }
}