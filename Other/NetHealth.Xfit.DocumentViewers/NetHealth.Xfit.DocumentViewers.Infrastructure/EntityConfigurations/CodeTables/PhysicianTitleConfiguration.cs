using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class PhysicianTitleConfiguration : IEntityTypeConfiguration<PhysicianTitle>
    {

        public void Configure(EntityTypeBuilder<PhysicianTitle> builder) 
        {
            builder.HasKey(pt => pt.IdNumber);
            builder.ToTable("tbl_CODE_PhysicianTitle");
        }
    }
}
