using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    internal class ReDocLegacyClinicalDocumentConfiguration : IEntityTypeConfiguration<ReDocLegacyClinicalDocument>
    {
        public void Configure(EntityTypeBuilder<ReDocLegacyClinicalDocument> builder)
        {
            builder.ToTable("tbl_ReDocLegacyClinicalXml");
            builder.HasKey(p => p.ReDocLegacyClinicalId);
        }
    }
}
