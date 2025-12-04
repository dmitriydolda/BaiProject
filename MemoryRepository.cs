using BaiProject.resources;
using Grpc.Core;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace BaiProject;

public class MemoryRepository
{
    private const string QdrantHost =
        "localhost";

    private readonly QdrantClient _client;
    private const string Collection = "memory_relationships";

    public MemoryRepository()
    {
        _client = new QdrantClient(host: QdrantHost, port: 6334, https: false);
    }

    public async Task getCollections()
    {
        var listCollectionsAsync = await _client.ListCollectionsAsync();
        if (!listCollectionsAsync.Any())
        {
            Console.WriteLine("No collections found");
        }

        foreach (var collection in listCollectionsAsync)
        {
            Console.WriteLine(collection);
        }
    }

    // --------------------------------------
    // INSERT MEMORY ENTRY
    // --------------------------------------
    public async Task InsertMemoryAsync(float[] embedding, MemoryPayload payload)
    {
        Console.WriteLine("💾Inserting memory...");
        var id = Guid.NewGuid();
        payload.MemoryEntry.Id = id.ToString();
        await _client.UpsertAsync(payload.Collection, [
            new PointStruct
            {
                Id = id,
                Vectors = embedding,
                Payload = { MemoryEntry.ToMapField(payload.MemoryEntry) }
            }
        ]);
        Console.WriteLine($"Inserted memory: ${payload.MemoryEntry.Content}");
    }

    // --------------------------------------
    // SEARCH MEMORY BY QUERY VECTOR
    // --------------------------------------
    public async Task<List<MemoryEntry>> SearchAsync(float[] queryEmbedding, ulong limit = 5)
    {
        var result = await _client.SearchAsync(Collection, queryEmbedding, limit: limit);

        return result.Select(x =>
            MemoryEntry.FromJson(x.Payload.ToString())
        ).ToList();
    }

    public async Task<List<MemoryEntry>> SearchRandomAsync()
    {
        var result = await _client.QueryAsync(Collection, Sample.Random);
        return result.Select(point => MemoryEntry.FromJson(point.Payload.ToString())).ToList();
    }

    public async Task DeleteCollectionAsync(string collection)
    {
        await _client.DeleteCollectionAsync(collection);
        Console.WriteLine($"Deleted collection: {collection}");
    }

    // // --------------------------------------
    // // UPDATE A MEMORY (overwrite importance, last_used, etc.)
    // // --------------------------------------
    // public async Task UpdateMemoryAsync(string memoryId, Action<MemoryEntry> apply)
    // {
    //     // Retrieve existing memory
    //     var existing = await GetByIdAsync(memoryId);
    //     if (existing == null) return;
    //
    //     apply(existing); // modify fields
    //
    //     // Store update
    //     await InsertMemoryAsync(existing.Embedding!, existing);
    // }
    //
    // // --------------------------------------
    // // GET MEMORY BY ID
    // // --------------------------------------
    // public async Task<MemoryEntry?> GetByIdAsync(string id)
    // {
    //     var result = await _client.RetrieveAsync(_collection, new[] { id });
    //     if (result.Count == 0) return null;
    //
    //     return JsonSerializer.Deserialize<MemoryEntry>(result.First().Payload.ToString());
    // }
    public async Task CreateCollection(string collectionName)
    {
        Console.WriteLine($"Creating collection: {collectionName}");
        try
        {
            await _client.CreateCollectionAsync(
                collectionName,
                new VectorParams
                {
                    Size = 1536, // embedding dimension
                    Distance = Distance.Cosine
                });
        }
        catch (RpcException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}