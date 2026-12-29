using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KafalaHub.infra.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Action)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(a => a.EntityName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(a => a.Details)
               .HasMaxLength(1000);

        builder.Property(a => a.Timestamp)
               .HasDefaultValueSql("NOW()");

        builder.HasOne(a => a.User)
               .WithMany()
               .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.Timestamp);
        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => a.Action);
    }
}