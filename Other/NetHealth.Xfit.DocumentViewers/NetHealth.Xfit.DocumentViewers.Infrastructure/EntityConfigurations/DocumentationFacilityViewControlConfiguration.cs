using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentationFacilityViewControlConfiguration : IEntityTypeConfiguration<DocumentationFacilityViewControl>
    {
        public void Configure(EntityTypeBuilder<DocumentationFacilityViewControl> builder)
        {
            builder.HasKey(dfvc => dfvc.DocumentationFacilityViewControlsId);
            builder.ToTable("tbl_DocumentationFacilityViewControls");
            builder.HasOne(dfvc => dfvc.DocumentationViewControl)
              .WithMany(dfv => dfv.DocumentationFacilityViewControls)
              .HasForeignKey(dfvc => dfvc.DocumentationViewControlId);
        }
    }
}
