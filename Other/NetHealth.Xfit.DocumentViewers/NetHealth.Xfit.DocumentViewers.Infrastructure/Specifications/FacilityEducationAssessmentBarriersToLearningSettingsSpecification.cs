using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using System;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Specifications
{
    public class FacilityEducationAssessmentBarriersToLearningSettingsSpecification : SpecificationBase<FacilityEducationAssessmentBarriersToLearningSettings>
    {
        public int FacilityId { get; set; }
        public DateTime? DateAdded { get; set; }
        public FacilityEducationAssessmentBarriersToLearningSettingsSpecification()
        {
            this.FacilityId = int.MinValue;
            this.DateAdded = null;
        }

        public override IQueryable<FacilityEducationAssessmentBarriersToLearningSettings> Filter(IQueryable<FacilityEducationAssessmentBarriersToLearningSettings> query)
        {
            if (this.FacilityId != int.MinValue)
            {
                query = query.Where(p => p.FacilityID == this.FacilityId);
            }

            if (this.DateAdded != DateTime.MinValue)
            {
                query = query.Where(p => p.DateAdded <= this.DateAdded);
            }

            return query;
        }
    }
}
