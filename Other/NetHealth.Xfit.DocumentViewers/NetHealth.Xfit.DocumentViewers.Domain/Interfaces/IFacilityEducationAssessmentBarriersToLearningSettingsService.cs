using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces
{
    public interface IFacilityEducationAssessmentBarriersToLearningSettingsService
    {
        Task<FacilityEducationAssessmentBarriersToLearningSettingsModel> GetFacilityEducationAssessmentBarriersToLearning(int facilityId, DateTime forDate);
    }
}
