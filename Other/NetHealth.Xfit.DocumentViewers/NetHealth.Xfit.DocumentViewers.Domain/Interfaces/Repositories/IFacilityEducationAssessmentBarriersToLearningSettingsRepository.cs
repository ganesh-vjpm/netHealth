using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories
{
    public interface IFacilityEducationAssessmentBarriersToLearningSettingsRepository
    {
        Task<FacilityEducationAssessmentBarriersToLearningSettings> GetFacilityEducationAssessmentBarriersToLearningSettings(int facilityId, DateTime forDate);
    }
}
