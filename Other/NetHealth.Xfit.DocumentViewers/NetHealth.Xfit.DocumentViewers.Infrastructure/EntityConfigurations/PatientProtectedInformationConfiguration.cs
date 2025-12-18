using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class PatientProtectedInformationConfiguration : IEntityTypeConfiguration<PatientProtectedInformationModel>
    {
        public void Configure(EntityTypeBuilder<PatientProtectedInformationModel> builder)
        {
            builder.ToTable("tbl_ProtectedInformation_PatientDocument");
            builder.HasKey(h => h.DocumentId);
        }
    }
}