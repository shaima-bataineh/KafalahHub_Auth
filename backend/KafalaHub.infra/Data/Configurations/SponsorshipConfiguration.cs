using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KafalaHub.infra.Data.Configurations
{
    public class SponsorshipConfiguration : IEntityTypeConfiguration<Sponsorship>
    {
        public void Configure(EntityTypeBuilder<Sponsorship> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.MonthlyAmount)
                   .HasPrecision(18, 2);

            builder.Property(s => s.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(s => s.DecisionReason)
                   .HasMaxLength(500);

            builder.Property(s => s.RequestedAt)
                   .HasDefaultValueSql("NOW()");

            builder.HasOne(s => s.Beneficiary)
                   .WithMany(b => b.Sponsorships)
                   .HasForeignKey(s => s.BeneficiaryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Sponsor)
                   .WithMany()
                   .HasForeignKey(s => s.SponsorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => s.BeneficiaryId)
       .IsUnique()
       .HasFilter("\"Status\" IN ('Active', 'Paused')")
       .HasDatabaseName("IX_Sponsorships_BeneficiaryId_ActiveOrPaused");
            builder.HasIndex(s => new { s.Status, s.NextDueDate });
        }
    }
}
