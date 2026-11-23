using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KafalaHub.infra.Data.Configurations
{
    public class BeneficiaryConfiguration : IEntityTypeConfiguration<Beneficiary>
    {
        public void Configure(EntityTypeBuilder<Beneficiary> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(b => b.FirstName)
                   .IsRequired()
                   .HasMaxLength(60);
            builder.Property(b => b.Gender)
        .HasConversion<string>()
        .HasMaxLength(20)
        .IsRequired();

            builder.Property(b => b.City)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(b => b.GuardianName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(b => b.GuardianPhone)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(b => b.SchoolGrade)
                   .HasMaxLength(100);

            builder.Property(b => b.Story)
                   .IsRequired()
                   .HasMaxLength(2000);

            builder.Property(b => b.MonthlyNeed)
                   .HasPrecision(18, 2);

            builder.Property(b => b.PhotoUrl)
                   .HasMaxLength(500);

            builder.Property(b => b.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30);


            builder.HasIndex(b => b.Status);
            builder.HasIndex(b => b.City);

            builder.HasOne(b => b.CreatedBy)
                   .WithMany()
                   .HasForeignKey(b => b.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
