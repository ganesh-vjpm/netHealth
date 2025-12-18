using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("tbl_AuditLog", "dbo");

            builder.HasKey(x => x.LogID);

            builder.Property(x => x.LogID)
                .HasColumnName("LogID")
                .ValueGeneratedOnAdd();            
        }
    }
}
