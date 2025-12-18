using AutoMapper;
using NetHealth.Caching.Proxies.Contracts;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
	public class ClinicianService :ServiceBase, IClinicianService
    {
        private readonly IDistributedCachingProxy<PersonModel> _personCache;
        private readonly IClinicianRepository _clinicianRepository;

		public ClinicianService(IMapper mapper, ILogService logger, IClinicianRepository clinicianRepo, IDistributedCachingProxy<PersonModel> personCache) : base(mapper, logger)
        {
			_clinicianRepository = clinicianRepo;
            _personCache = personCache;

        }

		public async Task<string> GetClinicianFormalName(int? clinicianId)
		{
			if (!clinicianId.HasValue)
			{
				return string.Empty;
			}
            var clinmodel =await GetPersonCachedValue($"Clinician_{clinicianId}");

            if(clinmodel != null)
                return clinmodel.FormalNameWithoutMiddleInitial;

            var clinician = await _clinicianRepository.GetClinician(clinicianId);
			if (clinician != null)
			{  
                var model = Mapper.Map<PersonModel>(clinician);
                await SetPersonCachedValue($"Clinician_{clinicianId}", model);
				return model.FormalNameWithoutMiddleInitial;
			}

			return string.Empty;
		}

        private async Task<PersonModel> GetPersonCachedValue(string key)
        {
            try
            {
                return await _personCache.GetObject(key) as PersonModel;
            }
            catch (System.Exception x)
            { LogError(x, $"Error getting Cached PersonModel: {key}"); }
            return null;
        }

        private async Task SetPersonCachedValue(string key, PersonModel value)
        {
            try
            {
                await _personCache.PutObject(key, value);
            }
            catch (System.Exception x)
            { LogError(x, $"Error setting Cached PersonModel: {key}; Value{value}"); }
            return;

        }
    }
}
