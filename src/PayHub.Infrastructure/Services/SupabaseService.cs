using Microsoft.Extensions.Options;
using PayHub.Infrastructure.Configuration;
using Supabase;

namespace PayHub.Infrastructure.Services;

public interface ISupabaseService
{
    Client GetClient();
    Task<Client> GetInitializedClientAsync();
}

public class SupabaseService : ISupabaseService
{
    private readonly Configuration.SupabaseOptions _options;
    private Client? _client;
    private readonly SemaphoreSlim _initSemaphore = new(1, 1);

    public SupabaseService(IOptions<Configuration.SupabaseOptions> options)
    {
        _options = options.Value;
    }

    public Client GetClient()
    {
        if (_client == null)
        {
            var url = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? _options.Url;
            var key = Environment.GetEnvironmentVariable("SUPABASE_KEY") ?? _options.Key;
            
            var clientOptions = new Supabase.SupabaseOptions
            {
                AutoConnectRealtime = true
            };
            
            _client = new Client(url, key, clientOptions);
        }
        
        return _client;
    }

    public async Task<Client> GetInitializedClientAsync()
    {
        if (_client == null)
        {
            await _initSemaphore.WaitAsync();
            try
            {
                if (_client == null)
                {
                    var url = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? _options.Url;
                    var key = Environment.GetEnvironmentVariable("SUPABASE_KEY") ?? _options.Key;
                    
                    var clientOptions = new Supabase.SupabaseOptions
                    {
                        AutoConnectRealtime = true
                    };
                    
                    _client = new Client(url, key, clientOptions);
                    await _client.InitializeAsync();
                }
            }
            finally
            {
                _initSemaphore.Release();
            }
        }
        
        return _client;
    }

}