using System.Text;
using OpenAI.Chat;

namespace BaiProject;

public class GptModelBase
{
    public static string OpenApiKey { get; } = Environment.GetEnvironmentVariable("OPENAPI_KEY") ?? "";

    public async Task<string> prompt(string prompt)
    {
        ChatClient chatClient = new("gpt-5-nano", OpenApiKey);
        Console.WriteLine($"Sending promt: {prompt}");
        var clientResult = await chatClient.CompleteChatAsync(ChatMessage.CreateUserMessage(prompt));
        
        StringBuilder stringBuilder = new();
        var chatMessageContentParts = clientResult.Value.Content.ToList();
        foreach (var messageContentPart in chatMessageContentParts)
        {
            stringBuilder.Append(messageContentPart.Text);
        }

        Console.WriteLine($"Response content: {Environment.NewLine} {stringBuilder}");
        return stringBuilder.ToString();
    }
}