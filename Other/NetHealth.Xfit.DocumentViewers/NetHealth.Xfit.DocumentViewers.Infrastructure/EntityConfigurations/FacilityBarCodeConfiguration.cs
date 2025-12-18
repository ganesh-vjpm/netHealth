using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilityBarCodeConfiguration : IEntityTypeConfiguration<FacilityBarCode>
    {
        public void Configure(EntityTypeBuilder<FacilityBarCode> builder)
        {
            builder.HasKey(da => da.FacilityBarCodeId);
            builder.ToTable("tbl_FacilityBarCode");
        }
    }
}
