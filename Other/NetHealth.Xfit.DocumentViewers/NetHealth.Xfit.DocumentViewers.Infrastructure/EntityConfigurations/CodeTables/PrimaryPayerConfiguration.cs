using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class PrimaryPayerConfiguration : IEntityTypeConfiguration<PrimaryPayer>
    {
        public void Configure(EntityTypeBuilder<PrimaryPayer> builder) 
        {
            builder.HasKey(pp => pp.IdNumber);
            builder.ToTable("tbl_Code_PrimaryPayer");
        }
    }
}
