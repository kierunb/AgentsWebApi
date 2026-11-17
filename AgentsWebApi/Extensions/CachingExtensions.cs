using Microsoft.Extensions.Caching.Hybrid;

namespace AgentsWebApi.Extensions;

public static class CachingExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public void AddCaching()
        {
            builder.Services.AddHybridCache(options =>
            {
                options.MaximumPayloadBytes = 1024 * 1024;
                options.MaximumKeyLength = 1024;
                options.DefaultEntryOptions = new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(5),
                    LocalCacheExpiration = TimeSpan.FromMinutes(5),
                };
            });
        }
    }
}
