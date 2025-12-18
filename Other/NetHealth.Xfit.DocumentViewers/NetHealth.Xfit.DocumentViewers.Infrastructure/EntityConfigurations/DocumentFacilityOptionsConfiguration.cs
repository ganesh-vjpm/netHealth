using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentFacilityOptionsConfiguration : IEntityTypeConfiguration<DocumentFacilityOption>
    {
        public void Configure(EntityTypeBuilder<DocumentFacilityOption> builder)
        {
            builder.HasKey(da => da.DocumentFacilityOptionID);
            builder.ToTable("tbl_DocumentFacilityOptions");
        }
        
    }
}
