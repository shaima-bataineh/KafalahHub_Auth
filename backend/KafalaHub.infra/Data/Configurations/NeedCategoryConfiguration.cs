using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KafalaHub.infra.Data.Configurations
{
    public class NeedCategoryConfiguration : IEntityTypeConfiguration<NeedCategory>
    {
        public void Configure(EntityTypeBuilder<NeedCategory> builder)
        {
            builder.HasKey(nc => nc.Id);

            builder.Property(nc => nc.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(nc => nc.Name)
                   .IsUnique();

            builder.Property(nc => nc.Description)
                   .HasMaxLength(500);
            builder.Property(nc => nc.ImageUrl).HasMaxLength(300);
        }
    }
}
