using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;


namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class MasterDocumentOptionConfiguration : IEntityTypeConfiguration<MasterDocumentOption>
    {
        public void Configure(EntityTypeBuilder<MasterDocumentOption> builder)
        {
            builder.HasKey(da => da.DocumentType);
            builder.ToTable("tbl_DocumentMasterOptions");
        }

    }
}
