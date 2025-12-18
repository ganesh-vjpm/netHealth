using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Reflection.Emit;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations
{
    public class DocumentHistoryConfiguration : IEntityTypeConfiguration<DocumentHistoryEntity>
    {
        public void Configure(EntityTypeBuilder<DocumentHistoryEntity> builder)
        {
            builder.HasNoKey();
        }
    }
}
