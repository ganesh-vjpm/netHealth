using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class CustomPharmacyConfiguration : IEntityTypeConfiguration<CustomPharmacy>
    {
        public void Configure(EntityTypeBuilder<CustomPharmacy> builder)
        {
            builder.ToTable("tbl_CustomPharmacy");
            builder.HasKey(h => h.CustomPharmacyID);
        }
    }
}