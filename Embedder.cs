using OpenAI.Embeddings;

namespace BaiProject.resources;

public class Embedder
{
    private const string GptModel = "text-embedding-3-small";

    public async Task<ReadOnlyMemory<float>> Embed(string toEmbed)
    {
        EmbeddingClient client = new(GptModel, GptModelBase.OpenApiKey);

        OpenAIEmbedding embeddingResult = await client.GenerateEmbeddingAsync(toEmbed);
        var vector = embeddingResult.ToFloats();
        return vector;
    }
}