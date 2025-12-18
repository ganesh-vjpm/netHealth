using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilitySettingsInstanceConfiguration : IEntityTypeConfiguration<FacilitySettingsInstance>
    {
        public void Configure(EntityTypeBuilder<FacilitySettingsInstance> builder)
        {
            builder.HasKey(fi => fi.FacilityInstanceID);
            builder.ToTable("tbl_SettingsFacilityInstances");
            builder.HasMany(fi => fi.Settings)
                .WithOne(fit => fit.FacilitySettingsInstance)
                .HasForeignKey(fit => fit.FacilityInstanceID);
        }
    }
}
