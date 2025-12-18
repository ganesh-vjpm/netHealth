using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;
namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilityFooterConfiguration : IEntityTypeConfiguration<FacilityFooter>
    {
        public void Configure(EntityTypeBuilder<FacilityFooter> builder)
        {
            builder.HasKey(da => da.FacilityFooterID);
            builder.ToTable("tbl_FacilityFooter");
            builder.HasOne( x => x.LeftColumnLayout)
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
