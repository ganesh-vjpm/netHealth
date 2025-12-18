using Microsoft.Extensions.Caching.Distributed;
using NetHealth.Caching.Proxies;
using NetHealth.Xfit.DocumentViewers.Domain;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class PersonCacheProxy : DistributedCachingProxy<PersonModel>
    {
        public PersonCacheProxy(IDistributedCache cache) : base(cache)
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
                SlidingExpiration = TimeSpan.FromMinutes(30)
            };
        }
    }
}
