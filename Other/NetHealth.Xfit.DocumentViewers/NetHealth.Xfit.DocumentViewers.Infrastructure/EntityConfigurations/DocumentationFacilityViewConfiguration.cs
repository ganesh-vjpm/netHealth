using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentationFacilityViewConfiguration : IEntityTypeConfiguration<DocumentationFacilityView>
    {
        public void Configure(EntityTypeBuilder<DocumentationFacilityView> builder)
        {
            builder.HasKey(dfv => dfv.DocumentationFacilityViewId);
            builder.ToTable("tbl_DocumentationFacilityViews");
            builder.HasMany(dfv => dfv.DocumentationFacilityViewControls)
              .WithOne(dfvc => dfvc.DocumentationFacilityView)
              .HasForeignKey(dfvc => dfvc.DocumentationFacilityViewId);
        }
    }
}
