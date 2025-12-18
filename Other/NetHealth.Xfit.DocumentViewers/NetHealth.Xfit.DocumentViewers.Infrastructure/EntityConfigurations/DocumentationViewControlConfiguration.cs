using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentationViewControlConfiguration : IEntityTypeConfiguration<DocumentationViewControl>
    {
        public void Configure(EntityTypeBuilder<DocumentationViewControl> builder)
        {
            builder.HasKey(dvc => dvc.DocumentationViewControlId);
            builder.ToTable("tbl_DocumentationViewControls");
            builder.HasMany(dvc => dvc.DocumentationFacilityViewControls)
              .WithOne(dfvc => dfvc.DocumentationViewControl)
              .HasForeignKey(dfvc => dfvc.DocumentationViewControlId);
        }
    }
}
