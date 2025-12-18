using Microsoft.Extensions.Caching.Distributed;
using NetHealth.Caching.Proxies;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class TreatmentCycleCacheProxy : DistributedCachingProxy<TreatmentCycleModel>
    {
        public TreatmentCycleCacheProxy(IDistributedCache cache) : base(cache)
        {
        }

        protected override async Task<string> FormatKey(string key)
        {
            return $"TreatmentCycle_{key}";
        }

        protected override DistributedCacheEntryOptions GetCacheOptions()
        {
            return new DistributedCacheEntryOptions()
            {
                SlidingExpiration = TimeSpan.FromHours(1)
            };
        }
    }
}
