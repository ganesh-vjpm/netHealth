using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class HomeHealthCompanyConfiguration : IEntityTypeConfiguration<HomeHealthCompany>
    {
        public void Configure(EntityTypeBuilder<HomeHealthCompany> builder)
        {
            builder.ToTable("tbl_HomeHealthCompanies");
            builder.HasKey(h => h.HomeHealthCompanyID);
        }
    }
}