using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
   public class VisitConfiguration : IEntityTypeConfiguration<Visit>
    {
        public void Configure(EntityTypeBuilder<Visit> builder)
        {
            builder.HasKey(da => da.VisitID);
            builder.ToTable("tbl_Visit");
            builder.Property(v => v.Notes).HasMaxLength(500);
            builder.Property(v => v.MissedVisitPrediction).HasColumnType("int");
        }
    }
}