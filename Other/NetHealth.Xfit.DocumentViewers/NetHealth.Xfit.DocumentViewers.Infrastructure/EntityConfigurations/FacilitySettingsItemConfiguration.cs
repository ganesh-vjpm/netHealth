using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class FacilitySettingsItemConfiguration : IEntityTypeConfiguration<FacilitySettingsItem>
    {
        public void Configure(EntityTypeBuilder<FacilitySettingsItem> builder)
        {
            builder.HasKey(fi => fi.FacilityItemId);
            builder.ToTable("tbl_SettingsFacilityItems");
        }
    }
}
