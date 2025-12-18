using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class ComponentOfCareConfiguration: IEntityTypeConfiguration<ComponentOfCare>
    {
        public void Configure(EntityTypeBuilder<ComponentOfCare> builder)
        {
            builder.ToTable("tbl_CODE_ComponentOfCare");
            builder.HasKey(v => v.IdNumber);
        }
    }
}
