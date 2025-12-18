using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories;
using NetHealth.Xfit.DocumentViewers.Infrastructure.Specifications;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Repositories
{
    public class FacilityEducationAssessmentBarriersToLearningSettingsRepository : IFacilityEducationAssessmentBarriersToLearningSettingsRepository
    {

        private readonly IDboContext<DocumentDataContext> _docDataContext;

        public FacilityEducationAssessmentBarriersToLearningSettingsRepository(IDboContext<DocumentDataContext> docDataContext)
        {
            _docDataContext = docDataContext;
        }

        public async Task<FacilityEducationAssessmentBarriersToLearningSettings> GetFacilityEducationAssessmentBarriersToLearningSettings(int facilityId, DateTime forDate)
        {
            var spec = new FacilityEducationAssessmentBarriersToLearningSettingsSpecification()
            {
               FacilityId = facilityId,
               DateAdded = forDate
            };
            return await _docDataContext.GetEntityRepository<FacilityEducationAssessmentBarriersToLearningSettings>()
                .Filter(spec)
                .OrderByDescending(x => x.DateAdded)
                .FirstOrDefaultAsync();
        }
    }
}
