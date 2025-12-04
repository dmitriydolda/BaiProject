using System.Net.Http.Headers;

namespace BaiProject;

public class Transcriber
{
    public static async Task<string> TranscribeWithOpenAI(string audioFilePath)
    {
        const string apiKey =
            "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";

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("gpt-4o-mini-transcribe"), "model");

        await using var fs = File.OpenRead(audioFilePath);
        var streamContent = new StreamContent(fs);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
        form.Add(streamContent, "file", Path.GetFileName(audioFilePath));

        Console.WriteLine("🛰️ Sending to OpenAI...");
        var response = await httpClient.PostAsync("https://api.openai.com/v1/audio/transcriptions", form);
        var responseText = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"📝 Transcription: {responseText}");
        return responseText;
    }
}