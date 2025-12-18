using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class AddendumConfiguration : IEntityTypeConfiguration<Addendum>
    {
        public void Configure(EntityTypeBuilder<Addendum> builder)
        {
            builder.HasKey(da => da.AddendumId);
            builder.ToTable("tbl_addendums");
        }
    }
}