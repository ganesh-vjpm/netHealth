using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilityEducationAssessmentBarriersToLearningSettingsConfiguration : IEntityTypeConfiguration<FacilityEducationAssessmentBarriersToLearningSettings>
    {
        public void Configure(EntityTypeBuilder<FacilityEducationAssessmentBarriersToLearningSettings> builder)
        {
            builder.HasKey(da => da.FacilityEducationAssessmentBarriersToLearningSettingsID);
            builder.ToTable("tbl_FacilityEducationAssessmentBarriersToLearningSettings");
        }
    }
}
