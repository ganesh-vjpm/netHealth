using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilityHeaderConfiguration : IEntityTypeConfiguration<FacilityHeader>
    {
        public void Configure(EntityTypeBuilder<FacilityHeader> builder)
        {
            builder.HasKey(da => da.FacilityHeaderID);
            builder.ToTable("tbl_FacilityHeader");
            builder.HasOne(x => x.LeftColumnLayout)
                .WithMany()
                .HasForeignKey(x => x.LeftColumn);
            builder.HasOne(x => x.RightColumnLayout)
           .WithMany()
           .HasForeignKey(x => x.RightColumn);
            builder.HasOne(x => x.CenterColumnLayout)
           .WithMany()
           .HasForeignKey(x => x.CenterColumn);
        }
    }
}
