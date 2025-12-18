using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class ElectronicSignatureConfiguration : IEntityTypeConfiguration<ElectronicSignature>
    {
        public void Configure(EntityTypeBuilder<ElectronicSignature> builder)
        {
            builder.HasKey(e => e.ElectronicSignatureID);
            builder.ToTable("tbl_ElectronicSignatures");
        }
    }
}
