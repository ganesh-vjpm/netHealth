using Microsoft.Extensions.Caching.Distributed;
using NetHealth.Caching.Proxies;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class CodeTableCacheProxy : DistributedCachingProxy<string>
    {
        public CodeTableCacheProxy(IDistributedCache cache) : base(cache)
        {
        }

        protected override async Task<string> FormatKey(string key)
        {
            return key;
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
