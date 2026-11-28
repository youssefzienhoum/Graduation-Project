using Localization.Domain.Contract;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Localization.Service.Services.Cache
{

    public sealed class MemoryTranslationCache(IDistributedCache distributedCache) : ITranslationCache
    {

        private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

        public async Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken = default)
        {
            var cachedData = await distributedCache.GetStringAsync(
                key,
                cancellationToken);

            if (string.IsNullOrEmpty(cachedData))
                return default;

            return JsonSerializer.Deserialize<T>(cachedData, JsonOptions);
        }

        public async Task SetAsync<T>(
            string key,
            T value,
            TimeSpan expiration,
            CancellationToken cancellationToken = default)
        {
            var serializedData = JsonSerializer.Serialize(value, JsonOptions);

            await distributedCache.SetStringAsync(
                key,
                serializedData,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                },
                cancellationToken);
        }

        public async Task RemoveAsync(
            string key,
            CancellationToken cancellationToken = default)
        {
            await distributedCache.RemoveAsync(key, cancellationToken);
        }
    }
}
