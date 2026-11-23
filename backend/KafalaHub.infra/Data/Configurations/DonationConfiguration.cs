using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Data.Configurations
{
    public class DonationConfiguration : IEntityTypeConfiguration<Donation>
    {
        public void Configure(EntityTypeBuilder<Donation> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Amount)
                   .HasPrecision(18, 2);

            builder.Property(d => d.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(d => d.GatewayReference)
                   .HasMaxLength(200);


            builder.HasIndex(d => d.GatewayReference)
                   .IsUnique()
                   .HasFilter("\"GatewayReference\" IS NOT NULL");

            builder.HasIndex(d => new { d.Status, d.PaidAt });

            builder.HasOne(d => d.Sponsor)
                   .WithMany()
                   .HasForeignKey(d => d.SponsorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Sponsorship)
                   .WithMany(s => s.Donations)
                   .HasForeignKey(d => d.SponsorshipId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.NeedCategory)
                   .WithMany()
                   .HasForeignKey(d => d.NeedCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // قاعدة الـ SRS: التبرع يتبع إما لكفالة أو لفئة احتياج، ولا يمكن الجمع بينهما
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Donations_Sponsorship_Or_NeedCategory",
                "(\"SponsorshipId\" IS NOT NULL AND \"NeedCategoryId\" IS NULL) OR (\"SponsorshipId\" IS NULL AND \"NeedCategoryId\" IS NOT NULL)"
            ));
        }
    }
}
