using StackExchange.Redis;
using Application.Responses;
using System.Text.Json;

public class ReferenceCache(IConfiguration config) : IDisposable
{
    readonly SemaphoreSlim gate = new(1);
    readonly ConnectionMultiplexer? redis = config["Redis"] is string host
        ? ConnectionMultiplexer.Connect(host + ",abortConnect=false,connectTimeout=700,connectRetry=0,asyncTimeout=500") : null;
    public bool Ready => redis == null || redis.IsConnected;

    public async Task<ApiResponse<T>> Read<T>(string key, Func<Task<ApiResponse<T>>> load)
    {
        if (redis?.IsConnected != true) return await load();
        await gate.WaitAsync();
        try
        {
            var db = redis.GetDatabase();
            RedisValue value;
            try { value = await db.StringGetAsync(key); }
            catch (RedisException) { return await load(); }
            if (value.HasValue) return JsonSerializer.Deserialize<ApiResponse<T>>(value.ToString())!;
            var result = await load();
            if (result.StatusCode == 200)
                try { await db.StringSetAsync(key, JsonSerializer.Serialize(result), TimeSpan.FromSeconds(60)); }
                catch (RedisException) { }
            return result;
        }
        finally { gate.Release(); }
    }

    public async Task Clear(string key)
    {
        if (redis == null) return;
        await gate.WaitAsync();
        try { await redis.GetDatabase().KeyDeleteAsync(key); }
        catch (RedisException) { }
        finally { gate.Release(); }
    }
    public void Dispose() { redis?.Dispose(); gate.Dispose(); }
}
