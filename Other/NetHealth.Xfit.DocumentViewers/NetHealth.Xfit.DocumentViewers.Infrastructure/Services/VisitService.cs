using AutoMapper;
using NetHealth.Caching.Proxies.Contracts;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class VisitService: ServiceBase, IVisitService
    {
        private readonly ICodeTablesService _codeTablesService;
        private readonly IVisitRepository _VisitRepo;
        private readonly ITreatmentCycleRepository _treatmentCycleRepo;
        private readonly IDistributedCachingProxy<PersonModel> _personCache;
        private readonly IDistributedCachingProxy<TreatmentCycleModel> _treatmentCycleCache;
        private readonly IPhysicianRepository _physicianRepo;

        public VisitService(IMapper mapper, ILogService logger, IVisitRepository visitRepo, ITreatmentCycleRepository treatmentCycleRepo,ICodeTablesService codeTableSvc,
            IDistributedCachingProxy<PersonModel> personCache, IDistributedCachingProxy<TreatmentCycleModel> treatmentCycleCache
            , IPhysicianRepository physicianRepo) : base(mapper, logger)
        {
            _VisitRepo= visitRepo;
            _codeTablesService = codeTableSvc;
            _treatmentCycleRepo= treatmentCycleRepo;
            _personCache= personCache;
           _treatmentCycleCache= treatmentCycleCache;
            _physicianRepo= physicianRepo;
        }

        private async Task<TreatmentCycleModel> GetTreatmentCycle(int? treatmentCycleId)
        { 
            if(treatmentCycleId==null) return null;

            var model = await GetTreatmentCycleCachedValue(treatmentCycleId.Value);

            if (model != null)
            { return model; }

            var tc = await _treatmentCycleRepo.GetTreatmentCycle(treatmentCycleId.Value);
            if(tc==null) return null;
            
            model = Mapper.Map<TreatmentCycleModel>(tc);
            await SetTreatmentCycleCachedValue(treatmentCycleId.Value, model);
            return model;

        }


        public async Task<PersonModel> GetPhysician(int? physicianId)
        {
            if (physicianId == null) return null;

            var model = await GetPersonCachedValue($"Physician_{physicianId.Value}");

            if (model != null)
            { return model; }

            var physician = await _physicianRepo.GetPhysician(physicianId.Value);
            if (physician == null) return null;

            model = Mapper.Map<PersonModel>(physician);
            await SetPersonCachedValue($"Physician_{physicianId.Value}", model);
            return model;

        }

        public async Task<VisitModel> GetVisit(int? visitId, int? patientId=null)
        {
            if (visitId == null) return null;

            var visit = await _VisitRepo.GetVisit(visitId.Value, patientId);
            if (visit == null) return null;

            var model = Mapper.Map<VisitModel>(visit);

            model.ComponentOfCare = await _codeTablesService.GetComponentOfCareValue(visit.ComponentOfCare);
            model.VisitType = await _codeTablesService.GetVisitType(visit.VisitTypeID);
            model.TreatmentCycle = await GetTreatmentCycle(visit.TreatmentCycleID);


            return model;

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

        private async Task<TreatmentCycleModel> GetTreatmentCycleCachedValue(int key)
        {
            try
            {
                return await _treatmentCycleCache.GetObject(key.ToString()) as TreatmentCycleModel;
            }
            catch (System.Exception x)
            { LogError(x, $"Error getting Cached TreatmentCycleModel: {key}"); }
            return null;
        }

        private async Task SetTreatmentCycleCachedValue(int key, TreatmentCycleModel value)
        {
            try
            {
                await _treatmentCycleCache.PutObject(key.ToString(), value);
            }
            catch (System.Exception x)
            { LogError(x, $"Error setting Cached TreatmentCycleModel: {key}; Value{value}"); }
            return;

        }
    }
}
