using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentArchiveConfiguration : IEntityTypeConfiguration<DocumentArchive>
    {
        public void Configure(EntityTypeBuilder<DocumentArchive> builder)
        {
            builder.HasKey(da => da.DocumentId);
            builder.ToTable("tbl_DocumentArchive");
        }
    }
}
