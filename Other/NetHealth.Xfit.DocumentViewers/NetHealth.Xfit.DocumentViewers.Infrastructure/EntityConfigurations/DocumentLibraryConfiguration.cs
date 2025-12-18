using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentLibraryConfiguration : IEntityTypeConfiguration<DocumentLibrary>
    {
        public void Configure(EntityTypeBuilder<DocumentLibrary> builder)
        {
            builder.HasKey(da => da.DocumentID);
            builder.ToTable("tbl_DocumentLibrary");
        }
    }
}
