using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KafalaHub.infra.Data.Configurations
{
    public class DisbursementConfiguration : IEntityTypeConfiguration<Disbursement>
    {
        public void Configure(EntityTypeBuilder<Disbursement> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Amount)
                   .HasPrecision(18, 2);

            builder.Property(d => d.Description)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(d => d.InvoiceUrl)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(d => d.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(d => d.DecisionReason)
                   .HasMaxLength(500);

            builder.HasOne(d => d.Beneficiary)
                   .WithMany(b => b.Disbursements)
                   .HasForeignKey(d => d.BeneficiaryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.NeedCategory)
                   .WithMany()
                   .HasForeignKey(d => d.NeedCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.RequestedBy)
                   .WithMany()
                   .HasForeignKey(d => d.RequestedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.DecidedBy)
                   .WithMany()
                   .HasForeignKey(d => d.DecidedById)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.Property(d => d.FundingSource)
.HasConversion<string>()
.HasMaxLength(30);

            builder.HasIndex(d => new { d.Status, d.FundingSource });
            builder.HasIndex(d => new { d.BeneficiaryId, d.Status });
        }
    }
}
