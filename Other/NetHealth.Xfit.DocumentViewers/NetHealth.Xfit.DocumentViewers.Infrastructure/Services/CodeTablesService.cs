using NetHealth.Caching.Proxies.Contracts;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class CodeTablesService : ICodeTablesService
    {
        private readonly ICodeTableRepository _componentofCareRepository;
        private readonly IDistributedCachingProxy<string> _cache;
        private readonly ILogService _logger;
        public CodeTablesService(ICodeTableRepository cocRepo, IDistributedCachingProxy<string> cache, ILogService logSvc)
        {
            _componentofCareRepository = cocRepo;
            _cache = cache;
            _logger = logSvc;
        }

        public async Task<string> GetComponentOfCareValue(int? CocId)
        {
            if (CocId == null) return null;
            string code = await GetCachedValue($"ComponentofCare_{CocId.Value}");
          
            if (!string.IsNullOrWhiteSpace(code))
            { return code; }

            var result = await _componentofCareRepository.GetComponentOfCare(CocId.Value);
            if(result==null) return null;
            await SetCachedValue($"ComponentofCare_{CocId.Value}", result.CodeValue);

            return result.CodeValue;
        }

        public async Task<string> GetVisitType(int? visitTypeCode)
        {
            if (visitTypeCode == null) return null;
            string visitType =  await GetCachedValue($"VisitType_{visitTypeCode.Value}");
           
            if (!string.IsNullOrWhiteSpace(visitType))
            { return visitType; }

            var result = await _componentofCareRepository.GetVisitType(visitTypeCode.Value);
            if (result == null) return null;
            await SetCachedValue($"VisitType_{visitTypeCode.Value}", result.CodeValue);
            return result.CodeValue;

        }

        public async Task<string> GetPrimaryPayer(int? primaryPayerCode)
        {
            if (primaryPayerCode == null) return null;
            string primaryPayer = await GetCachedValue($"PrimaryPayer_{primaryPayerCode.Value}");

            if (!string.IsNullOrWhiteSpace(primaryPayer))
            { return primaryPayer; }

            var result = await _componentofCareRepository.GetPrimaryPayer(primaryPayerCode.Value);
            if (result == null) return null;
            await SetCachedValue($"PrimaryPayer_{primaryPayerCode.Value}", result.CodeValue);
            return result.CodeValue;
        }

        private async Task<string> GetCachedValue(string key)
        {
            try
            {
                return await _cache.GetString(key);
            }
            catch (System.Exception x)
            { _logger.LogError(x, $"Error getting Cached Code: {key}"); }
            return null;
        }

        private async Task SetCachedValue(string key, string value)
        {
            try
            {
                await _cache.PutString(key, value);
            }
            catch (System.Exception x)
            { _logger.LogError(x, $"Error setting Cached Code: {key}; Value{value}"); }
            return;

        }
        }
}
