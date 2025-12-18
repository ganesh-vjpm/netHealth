using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentPrintLayoutControlsConfiguration : IEntityTypeConfiguration<DocumentPrintLayoutControls>
    {
        public void Configure(EntityTypeBuilder<DocumentPrintLayoutControls> builder)
        {
            builder.HasKey(da => da.DocumentPrintLayoutControlID);
            builder.ToTable("tbl_DocumentPrintLayoutControls");
          //  builder.HasMany()
          /// builder.HasOne(x => x.LeftColumnLayout)
           //     .WithMany()
           //  .HasForeignKey(x => x.LeftColumn);

        }
    }
}
