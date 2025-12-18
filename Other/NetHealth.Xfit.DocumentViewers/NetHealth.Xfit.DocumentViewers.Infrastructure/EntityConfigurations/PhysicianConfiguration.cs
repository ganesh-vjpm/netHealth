using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    internal class PhysicianConfiguration : IEntityTypeConfiguration<Physician>
    {
        public void Configure(EntityTypeBuilder<Physician> builder)
        {
            builder.ToTable("tbl_Physician");
            builder.HasKey(p => p.PhysicianID);

            builder.HasOne(p => p.PhysicianTitle)
            .WithMany()
            .HasForeignKey(p => p.PhysicianTitleID);
        }
    }
}
