using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    internal class ClinicianConfiguration : IEntityTypeConfiguration<Clinician>
    {
        public void Configure(EntityTypeBuilder<Clinician> builder)
        {
            builder.ToTable("tbl_Clinician");
            builder.HasKey(p => p.ClinicianID);
        }
    }
}
