using AutoMapper;
using NetHealth.Caching.Proxies.Contracts;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class FacilityEducationAssessmentBarriersToLearningSettingsService : ServiceBase, IFacilityEducationAssessmentBarriersToLearningSettingsService
    {
        private readonly IFacilityEducationAssessmentBarriersToLearningSettingsRepository _facilityEducationAssessmentBarriersToLearningSettingsRepository;
        public FacilityEducationAssessmentBarriersToLearningSettingsService(IMapper mapper, ILogService logger, IFacilityEducationAssessmentBarriersToLearningSettingsRepository facilityEducationAssessmentBarriersToLearningSettingsRepository) : base(mapper, logger)
        {
            _facilityEducationAssessmentBarriersToLearningSettingsRepository = facilityEducationAssessmentBarriersToLearningSettingsRepository;
        }

        public async Task<FacilityEducationAssessmentBarriersToLearningSettingsModel> GetFacilityEducationAssessmentBarriersToLearning(int facilityId, DateTime forDate)
        {
            var settings = await _facilityEducationAssessmentBarriersToLearningSettingsRepository.GetFacilityEducationAssessmentBarriersToLearningSettings(facilityId, forDate);
            var model = Mapper.Map<FacilityEducationAssessmentBarriersToLearningSettingsModel>(settings);
            return model;

        }
    }
}
