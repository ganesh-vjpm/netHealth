using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class ComponentOfCareInfoConfiguration : IEntityTypeConfiguration<ComponentOfCareInfo>
    {
        public void Configure(EntityTypeBuilder<ComponentOfCareInfo> builder)
        {
            builder.HasKey(da => da.ComponentOfCareInfoID);
            builder.ToTable("tbl_ComponentOfCareInfo");
            builder.HasQueryFilter(tc => tc.RecActive == 1);
        }
    }
}
