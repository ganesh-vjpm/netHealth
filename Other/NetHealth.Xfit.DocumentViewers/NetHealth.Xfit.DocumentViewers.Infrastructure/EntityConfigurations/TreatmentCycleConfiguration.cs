using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    internal class TreatmentCycleConfiguration : IEntityTypeConfiguration<TreatmentCycle>
    {
        public void Configure(EntityTypeBuilder<TreatmentCycle> builder)
        {
            builder.ToTable("tbl_TreatmentCycle");
            builder.HasKey(tc => tc.TreatmentCycleID);
        }
    }
}
