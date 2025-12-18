using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;
namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilityConfiguration:IEntityTypeConfiguration<Facility>
    {
        public void Configure(EntityTypeBuilder<Facility> builder)
        {
            builder.ToTable("tbl_facility");
            builder.HasKey(dl => dl.FacilityID);

            builder.HasOne(x => x.StorageLocation)
                .WithMany()
                .HasForeignKey(p => p.StorageLocationID);
        }
    }
}
