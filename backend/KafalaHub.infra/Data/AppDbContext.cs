using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<NeedCategory> NeedCategories => Set<NeedCategory>();
        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
        public DbSet<Sponsorship> Sponsorships => Set<Sponsorship>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<Disbursement> Disbursements => Set<Disbursement>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<BeneficiaryNeed> BeneficiaryNeeds => Set<BeneficiaryNeed>();



        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

    }
}
