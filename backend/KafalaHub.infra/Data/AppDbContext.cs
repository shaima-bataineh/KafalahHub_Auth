using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Roles> Roles => Set<Roles>();
        public DbSet<User> Users => Set<User>();
        public DbSet<NeedCategory> NeedCategories => Set<NeedCategory>();
        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
        public DbSet<Sponsorship> Sponsorships => Set<Sponsorship>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<Disbursement> Disbursements => Set<Disbursement>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<BeneficiaryNeed> BeneficiaryNeeds => Set<BeneficiaryNeed>();

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSeeding((context, _) =>
            {
                var now = DateTime.UtcNow;

                // 1. Roles (3)
                if (!context.Set<Roles>().Any())
                {
                    context.Set<Roles>().AddRange(
                        new Roles { Name = "Admin" },
                        new Roles { Name = "CaseOfficer" },
                        new Roles { Name = "Sponsor" }
                    );
                    context.SaveChanges();
                }

                // 2. Users (1 Admin, 2 Case Officers, 8 Sponsors)
                if (!context.Set<User>().Any())
                {
                    var adminRole = context.Set<Roles>().First(r => r.Name == "Admin");
                    var officerRole = context.Set<Roles>().First(r => r.Name == "CaseOfficer");
                    var sponsorRole = context.Set<Roles>().First(r => r.Name == "Sponsor");
                    var defaultHash = BCrypt.Net.BCrypt.HashPassword("Kafala@123");

                    context.Set<User>().AddRange(
                        new User { RoleId = adminRole.Id, FullName = "Ahmad Al-Mansour", Email = "admin@kafalahub.org", PhoneNumber = "+962790000001", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-8) },
                        new User { RoleId = officerRole.Id, FullName = "Lina Haddad", Email = "lina.officer@kafalahub.org", PhoneNumber = "+962790000002", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-7) },
                        new User { RoleId = officerRole.Id, FullName = "Tariq Al-Zoubi", Email = "tariq.officer@kafalahub.org", PhoneNumber = "+962790000003", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-7) },

                        new User { RoleId = sponsorRole.Id, FullName = "Omar Al-Quraan", Email = "sponsor1@kafalahub.org", PhoneNumber = "+962791111101", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-7) },
                        new User { RoleId = sponsorRole.Id, FullName = "Sara Al-Khatib", Email = "sponsor2@kafalahub.org", PhoneNumber = "+962791111102", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-6) },
                        new User { RoleId = sponsorRole.Id, FullName = "Khaled Nassar", Email = "sponsor3@kafalahub.org", PhoneNumber = "+962791111103", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-6) },
                        new User { RoleId = sponsorRole.Id, FullName = "Noor Al-Masri", Email = "sponsor4@kafalahub.org", PhoneNumber = "+962791111104", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-5) },
                        new User { RoleId = sponsorRole.Id, FullName = "Yousef Salem", Email = "sponsor5@kafalahub.org", PhoneNumber = "+962791111105", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-4) },
                        new User { RoleId = sponsorRole.Id, FullName = "Rana Darwish", Email = "sponsor6@kafalahub.org", PhoneNumber = "+962791111106", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-3) },
                        new User { RoleId = sponsorRole.Id, FullName = "Zaid Al-Momani", Email = "sponsor7@kafalahub.org", PhoneNumber = "+962791111107", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-2) },
                        new User { RoleId = sponsorRole.Id, FullName = "Hala Abadi", Email = "sponsor8@kafalahub.org", PhoneNumber = "+962791111108", PasswordHash = defaultHash, IsActive = true, CreatedAt = now.AddMonths(-1) }
                    );
                    context.SaveChanges();
                }

                // 3. NeedCategories (5)
                if (!context.Set<NeedCategory>().Any())
                {
                    context.Set<NeedCategory>().AddRange(
                        new NeedCategory { Name = "Education", Description = "School tuition, books, stationery, and tutoring." },
                        new NeedCategory { Name = "Health", Description = "Medical checkups, medications, and dental care." },
                        new NeedCategory { Name = "Food", Description = "Monthly nutrition parcels and healthy meals." },
                        new NeedCategory { Name = "Clothing", Description = "Seasonal clothing, school uniforms, and shoes." },
                        new NeedCategory { Name = "Housing", Description = "Rent assistance, heating, and essential home utilities." }
                    );
                    context.SaveChanges();
                }

                // 4. Beneficiaries (15: 4 Sponsored, 9 Waiting, 2 Inactive)
                if (!context.Set<Beneficiary>().Any())
                {
                    var officer1 = context.Set<User>().First(u => u.Email == "lina.officer@kafalahub.org");
                    var officer2 = context.Set<User>().First(u => u.Email == "tariq.officer@kafalahub.org");

                    context.Set<Beneficiary>().AddRange(
                        // Sponsored (4)
                        new Beneficiary { FullName = "Sami Mahmoud Ali", FirstName = "Sami", DateOfBirth = new DateOnly(2016, 4, 12), Gender = Gender.Male, City = "Amman", GuardianName = "Um Sami", GuardianPhone = "+962780000101", SchoolGrade = "4th Grade", Story = "Sami loves mathematics and dreams of becoming an engineer.", MonthlyNeed = 60m, Status = BeneficiaryStatus.Sponsored, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Layan Rami Hassan", FirstName = "Layan", DateOfBirth = new DateOnly(2015, 9, 3), Gender = Gender.Female, City = "Irbid", GuardianName = "Fatima Hassan", GuardianPhone = "+962780000102", SchoolGrade = "5th Grade", Story = "Layan enjoys reading Arabic poetry and drawing.", MonthlyNeed = 55m, Status = BeneficiaryStatus.Sponsored, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Hamza Bilal Obeidat", FirstName = "Hamza", DateOfBirth = new DateOnly(2014, 1, 22), Gender = Gender.Male, City = "Zarqa", GuardianName = "Amina Obeidat", GuardianPhone = "+962780000103", SchoolGrade = "6th Grade", Story = "Hamza is top of his class in science and plays football.", MonthlyNeed = 70m, Status = BeneficiaryStatus.Sponsored, CreatedById = officer2.Id },
                        new Beneficiary { FullName = "Salma Adel Khoury", FirstName = "Salma", DateOfBirth = new DateOnly(2017, 6, 18), Gender = Gender.Female, City = "Madaba", GuardianName = "Huda Khoury", GuardianPhone = "+962780000104", SchoolGrade = "3rd Grade", Story = "Salma loves painting and needs support for school supplies.", MonthlyNeed = 50m, Status = BeneficiaryStatus.Sponsored, CreatedById = officer2.Id },

                        // Waiting (9)
                        new Beneficiary { FullName = "Yazan Fadi Jaradat", FirstName = "Yazan", DateOfBirth = new DateOnly(2018, 2, 10), Gender = Gender.Male, City = "Irbid", GuardianName = "Mariam Jaradat", GuardianPhone = "+962780000105", SchoolGrade = "2nd Grade", Story = "Yazan is curious and loves building blocks and puzzles.", MonthlyNeed = 50m, Status = BeneficiaryStatus.Waiting, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Jana Nasser Al-Harbi", FirstName = "Jana", DateOfBirth = new DateOnly(2016, 11, 5), Gender = Gender.Female, City = "Amman", GuardianName = "Suad Al-Harbi", GuardianPhone = "+962780000106", SchoolGrade = "4th Grade", Story = "Jana dreams of becoming a doctor to help her community.", MonthlyNeed = 65m, Status = BeneficiaryStatus.Waiting, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Adam Kareem Saleh", FirstName = "Adam", DateOfBirth = new DateOnly(2013, 7, 29), Gender = Gender.Male, City = "Aqaba", GuardianName = "Nadia Saleh", GuardianPhone = "+962780000107", SchoolGrade = "7th Grade", Story = "Adam is passionate about computers and robotics.", MonthlyNeed = 75m, Status = BeneficiaryStatus.Waiting, CreatedById = officer2.Id },
                        new Beneficiary { FullName = "Mira Waleed Taha", FirstName = "Mira", DateOfBirth = new DateOnly(2019, 3, 14), Gender = Gender.Female, City = "Salt", GuardianName = "Rasha Taha", GuardianPhone = "+962780000108", SchoolGrade = "1st Grade", Story = "Mira just started school and enjoys storytelling.", MonthlyNeed = 45m, Status = BeneficiaryStatus.Waiting, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Karam Mazen Awad", FirstName = "Karam", DateOfBirth = new DateOnly(2015, 12, 1), Gender = Gender.Male, City = "Karak", GuardianName = "Samira Awad", GuardianPhone = "+962780000109", SchoolGrade = "5th Grade", Story = "Karam loves history and wants to become a teacher.", MonthlyNeed = 55m, Status = BeneficiaryStatus.Waiting, CreatedById = officer2.Id },
                        new Beneficiary { FullName = "Tala Samer Barakat", FirstName = "Tala", DateOfBirth = new DateOnly(2017, 8, 25), Gender = Gender.Female, City = "Amman", GuardianName = "Reem Barakat", GuardianPhone = "+962780000110", SchoolGrade = "3rd Grade", Story = "Tala excels in English and loves animals.", MonthlyNeed = 60m, Status = BeneficiaryStatus.Waiting, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Rayan Emad Rawashdeh", FirstName = "Rayan", DateOfBirth = new DateOnly(2014, 5, 9), Gender = Gender.Male, City = "Irbid", GuardianName = "Kholoud Rawashdeh", GuardianPhone = "+962780000111", SchoolGrade = "6th Grade", Story = "Rayan is hardworking and helps his younger siblings study.", MonthlyNeed = 65m, Status = BeneficiaryStatus.Waiting, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Nourhan Basel Issa", FirstName = "Nourhan", DateOfBirth = new DateOnly(2018, 10, 19), Gender = Gender.Female, City = "Zarqa", GuardianName = "Wafa Issa", GuardianPhone = "+962780000112", SchoolGrade = "2nd Grade", Story = "Nourhan enjoys drawing and needs winter clothing support.", MonthlyNeed = 50m, Status = BeneficiaryStatus.Waiting, CreatedById = officer2.Id },
                        new Beneficiary { FullName = "Zain Majed Smadi", FirstName = "Zain", DateOfBirth = new DateOnly(2016, 1, 30), Gender = Gender.Male, City = "Ajloun", GuardianName = "Mona Smadi", GuardianPhone = "+962780000113", SchoolGrade = "4th Grade", Story = "Zain loves nature walks and learning about plants.", MonthlyNeed = 55m, Status = BeneficiaryStatus.Waiting, CreatedById = officer2.Id },

                        // Inactive (2)
                        new Beneficiary { FullName = "Mostafa Hani Dabbas", FirstName = "Mostafa", DateOfBirth = new DateOnly(2008, 4, 5), Gender = Gender.Male, City = "Amman", GuardianName = "Hanan Dabbas", GuardianPhone = "+962780000114", SchoolGrade = "Graduated", Story = "Completed high school and transitioned to vocational training.", MonthlyNeed = 80m, Status = BeneficiaryStatus.Inactive, CreatedById = officer1.Id },
                        new Beneficiary { FullName = "Dina Eyad Qasem", FirstName = "Dina", DateOfBirth = new DateOnly(2015, 7, 17), Gender = Gender.Female, City = "Madaba", GuardianName = "Layla Qasem", GuardianPhone = "+962780000115", SchoolGrade = "5th Grade", Story = "Family relocated abroad and no longer requires local aid.", MonthlyNeed = 55m, Status = BeneficiaryStatus.Inactive, CreatedById = officer2.Id }
                    );
                    context.SaveChanges();
                }

                // 5. BeneficiaryNeeds (Many-to-Many)
                if (!context.Set<BeneficiaryNeed>().Any())
                {
                    var beneficiaries = context.Set<Beneficiary>().OrderBy(b => b.Id).ToList();
                    var categories = context.Set<NeedCategory>().OrderBy(c => c.Id).ToList();

                    var beneficiaryNeeds = new List<BeneficiaryNeed>();
                    for (int i = 0; i < beneficiaries.Count; i++)
                    {
                        beneficiaryNeeds.Add(new BeneficiaryNeed { BeneficiaryId = beneficiaries[i].Id, NeedCategoryId = categories[i % categories.Count].Id });
                        beneficiaryNeeds.Add(new BeneficiaryNeed { BeneficiaryId = beneficiaries[i].Id, NeedCategoryId = categories[(i + 1) % categories.Count].Id });
                    }

                    context.Set<BeneficiaryNeed>().AddRange(beneficiaryNeeds);
                    context.SaveChanges();
                }

                // 6. Sponsorships (8 across all statuses)
                if (!context.Set<Sponsorship>().Any())
                {
                    var beneficiaries = context.Set<Beneficiary>().OrderBy(b => b.Id).ToList();
                    var sponsorRole = context.Set<Roles>().First(r => r.Name == "Sponsor");
                    var sponsors = context.Set<User>().Where(u => u.RoleId == sponsorRole.Id).OrderBy(u => u.Id).ToList();

                    context.Set<Sponsorship>().AddRange(
                        new Sponsorship { BeneficiaryId = beneficiaries[0].Id, SponsorId = sponsors[0].Id, MonthlyAmount = 60m, Status = SponsorshipStatus.Active, RequestedAt = now.AddMonths(-6).AddDays(-3), DecisionAt = now.AddMonths(-6).AddDays(-2), StartDate = now.AddMonths(-6), NextDueDate = now.AddDays(3) },
                        new Sponsorship { BeneficiaryId = beneficiaries[1].Id, SponsorId = sponsors[1].Id, MonthlyAmount = 60m, Status = SponsorshipStatus.Active, RequestedAt = now.AddMonths(-5).AddDays(-4), DecisionAt = now.AddMonths(-5).AddDays(-2), StartDate = now.AddMonths(-5), NextDueDate = now.AddDays(18) },
                        new Sponsorship { BeneficiaryId = beneficiaries[2].Id, SponsorId = sponsors[2].Id, MonthlyAmount = 75m, Status = SponsorshipStatus.Active, RequestedAt = now.AddMonths(-4).AddDays(-2), DecisionAt = now.AddMonths(-4).AddDays(-1), StartDate = now.AddMonths(-4), NextDueDate = now.AddDays(-18) },
                        new Sponsorship { BeneficiaryId = beneficiaries[3].Id, SponsorId = sponsors[3].Id, MonthlyAmount = 50m, Status = SponsorshipStatus.Paused, RequestedAt = now.AddMonths(-5).AddDays(-5), DecisionAt = now.AddMonths(-5).AddDays(-4), StartDate = now.AddMonths(-5), NextDueDate = now.AddDays(-25) },
                        new Sponsorship { BeneficiaryId = beneficiaries[4].Id, SponsorId = sponsors[4].Id, MonthlyAmount = 55m, Status = SponsorshipStatus.Requested, RequestedAt = now.AddDays(-2) },
                        new Sponsorship { BeneficiaryId = beneficiaries[5].Id, SponsorId = sponsors[5].Id, MonthlyAmount = 70m, Status = SponsorshipStatus.Requested, RequestedAt = now.AddDays(-1) },
                        new Sponsorship { BeneficiaryId = beneficiaries[6].Id, SponsorId = sponsors[6].Id, MonthlyAmount = 75m, Status = SponsorshipStatus.Ended, RequestedAt = now.AddMonths(-6), DecisionAt = now.AddMonths(-6).AddDays(1), StartDate = now.AddMonths(-6).AddDays(1), EndDate = now.AddMonths(-2) },
                        new Sponsorship { BeneficiaryId = beneficiaries[7].Id, SponsorId = sponsors[7].Id, MonthlyAmount = 45m, Status = SponsorshipStatus.Rejected, RequestedAt = now.AddMonths(-1).AddDays(-5), DecisionAt = now.AddMonths(-1).AddDays(-4), DecisionReason = "Incomplete verification details at time of request." }
                    );
                    context.SaveChanges();
                }

                // 7. Donations (6 months of sponsorship + category donations)
                if (!context.Set<Donation>().Any())
                {
                    var sponsorships = context.Set<Sponsorship>().OrderBy(s => s.Id).ToList();
                    var categories = context.Set<NeedCategory>().OrderBy(c => c.Id).ToList();
                    var sponsorRole = context.Set<Roles>().First(r => r.Name == "Sponsor");
                    var sponsors = context.Set<User>().Where(u => u.RoleId == sponsorRole.Id).OrderBy(u => u.Id).ToList();

                    var donations = new List<Donation>();
                    int refCounter = 1;

                    for (int m = 5; m >= 0; m--)
                    {
                        var payDate = now.AddMonths(-m).AddDays(-2);

                        donations.Add(new Donation
                        {
                            SponsorId = sponsorships[0].SponsorId,
                            SponsorshipId = sponsorships[0].Id,
                            Amount = sponsorships[0].MonthlyAmount,
                            Status = DonationStatus.Paid,
                            GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                            PaidAt = payDate
                        });

                        if (m <= 4)
                        {
                            donations.Add(new Donation
                            {
                                SponsorId = sponsorships[1].SponsorId,
                                SponsorshipId = sponsorships[1].Id,
                                Amount = sponsorships[1].MonthlyAmount,
                                Status = DonationStatus.Paid,
                                GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                                PaidAt = payDate.AddDays(1)
                            });
                        }

                        if (m is >= 1 and <= 3)
                        {
                            donations.Add(new Donation
                            {
                                SponsorId = sponsorships[2].SponsorId,
                                SponsorshipId = sponsorships[2].Id,
                                Amount = sponsorships[2].MonthlyAmount,
                                Status = DonationStatus.Paid,
                                GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                                PaidAt = payDate.AddDays(2)
                            });
                        }

                        if (m is >= 2 and <= 4)
                        {
                            donations.Add(new Donation
                            {
                                SponsorId = sponsorships[3].SponsorId,
                                SponsorshipId = sponsorships[3].Id,
                                Amount = sponsorships[3].MonthlyAmount,
                                Status = DonationStatus.Paid,
                                GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                                PaidAt = payDate.AddDays(3)
                            });
                        }

                        donations.Add(new Donation
                        {
                            SponsorId = sponsors[(m + 3) % sponsors.Count].Id,
                            NeedCategoryId = categories[m % categories.Count].Id,
                            Amount = 40m + (m * 15m),
                            Status = DonationStatus.Paid,
                            GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                            PaidAt = payDate.AddHours(5)
                        });

                        donations.Add(new Donation
                        {
                            SponsorId = sponsors[(m + 5) % sponsors.Count].Id,
                            NeedCategoryId = categories[(m + 2) % categories.Count].Id,
                            Amount = 30m + (m * 10m),
                            Status = DonationStatus.Paid,
                            GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                            PaidAt = payDate.AddHours(10)
                        });
                    }

                    donations.Add(new Donation
                    {
                        SponsorId = sponsors[6].Id,
                        NeedCategoryId = categories[0].Id,
                        Amount = 50m,
                        Status = DonationStatus.Pending,
                        GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                        PaidAt = null
                    });

                    donations.Add(new Donation
                    {
                        SponsorId = sponsors[7].Id,
                        NeedCategoryId = categories[1].Id,
                        Amount = 35m,
                        Status = DonationStatus.Failed,
                        GatewayReference = $"SEED-PAYPAL-{refCounter++:D4}",
                        PaidAt = null
                    });

                    context.Set<Donation>().AddRange(donations);
                    context.SaveChanges();
                }

                // 8. Disbursements
                if (!context.Set<Disbursement>().Any())
                {
                    var beneficiaries = context.Set<Beneficiary>().OrderBy(b => b.Id).ToList();
                    var categories = context.Set<NeedCategory>().OrderBy(c => c.Id).ToList();
                    var admin = context.Set<User>().First(u => u.Email == "admin@kafalahub.org");
                    var officer1 = context.Set<User>().First(u => u.Email == "lina.officer@kafalahub.org");
                    var officer2 = context.Set<User>().First(u => u.Email == "tariq.officer@kafalahub.org");

                    context.Set<Disbursement>().AddRange(
                        new Disbursement { BeneficiaryId = beneficiaries[0].Id, NeedCategoryId = categories[0].Id, Amount = 45m, Description = "School uniform, backpack, and semester textbooks.", InvoiceUrl = "/uploads/invoices/sample-invoice-1.pdf", Status = DisbursementStatus.Paid, RequestedById = officer1.Id, DecidedById = admin.Id, PaidAt = now.AddMonths(-1).AddDays(-5) },
                        new Disbursement { BeneficiaryId = beneficiaries[0].Id, NeedCategoryId = categories[2].Id, Amount = 50m, Description = "Monthly family nutrition basket.", InvoiceUrl = "/uploads/invoices/sample-invoice-2.pdf", Status = DisbursementStatus.Paid, RequestedById = officer1.Id, DecidedById = admin.Id, PaidAt = now.AddDays(-10) },
                        new Disbursement { BeneficiaryId = beneficiaries[1].Id, NeedCategoryId = categories[1].Id, Amount = 65m, Description = "Dental checkup and prescribed vitamins.", InvoiceUrl = "/uploads/invoices/sample-invoice-3.pdf", Status = DisbursementStatus.Paid, RequestedById = officer1.Id, DecidedById = admin.Id, PaidAt = now.AddDays(-14) },
                        new Disbursement { BeneficiaryId = beneficiaries[2].Id, NeedCategoryId = categories[3].Id, Amount = 55m, Description = "Winter jacket and waterproof boots.", InvoiceUrl = "/uploads/invoices/sample-invoice-4.pdf", Status = DisbursementStatus.Approved, RequestedById = officer2.Id, DecidedById = admin.Id },
                        new Disbursement { BeneficiaryId = beneficiaries[1].Id, NeedCategoryId = categories[0].Id, Amount = 40m, Description = "After-school math tutoring fees.", InvoiceUrl = "/uploads/invoices/sample-invoice-5.pdf", Status = DisbursementStatus.Requested, RequestedById = officer1.Id },
                        new Disbursement { BeneficiaryId = beneficiaries[4].Id, NeedCategoryId = categories[4].Id, Amount = 250m, Description = "Unverified furniture purchase request.", InvoiceUrl = "/uploads/invoices/sample-invoice-6.pdf", Status = DisbursementStatus.Rejected, DecisionReason = "Amount exceeds category cap; please attach an itemized quotation.", RequestedById = officer2.Id, DecidedById = admin.Id }
                    );
                    context.SaveChanges();
                }

                // 9. Notifications
                if (!context.Set<Notification>().Any())
                {
                    var sponsorRole = context.Set<Roles>().First(r => r.Name == "Sponsor");
                    var sponsors = context.Set<User>().Where(u => u.RoleId == sponsorRole.Id).OrderBy(u => u.Id).ToList();
                    var officer1 = context.Set<User>().First(u => u.Email == "lina.officer@kafalahub.org");
                    var officer2 = context.Set<User>().First(u => u.Email == "tariq.officer@kafalahub.org");

                    context.Set<Notification>().AddRange(
                        new Notification { UserId = sponsors[0].Id, Title = "Payment Received", Message = "Thank you! Your $60.00 monthly sponsorship payment for Sami was confirmed.", Link = "/my-sponsorships", IsRead = true, CreatedAt = now.AddDays(-2) },
                        new Notification { UserId = sponsors[0].Id, Title = "Payment Reminder", Message = "Your next sponsorship payment for Sami is due in 3 days.", Link = "/my-sponsorships", IsRead = false, CreatedAt = now.AddHours(-3) },
                        new Notification { UserId = sponsors[3].Id, Title = "Sponsorship Paused", Message = "Your sponsorship for Salma has been paused due to an overdue payment.", Link = "/my-sponsorships", IsRead = false, CreatedAt = now.AddDays(-1) },
                        new Notification { UserId = officer1.Id, Title = "New Sponsorship Request", Message = "Yousef Salem requested to sponsor Yazan.", Link = "/sponsorships", IsRead = false, CreatedAt = now.AddDays(-2) },
                        new Notification { UserId = officer2.Id, Title = "Disbursement Approved", Message = "Your $55.00 clothing disbursement request for Hamza was approved.", Link = "/disbursements", IsRead = false, CreatedAt = now.AddDays(-1) }
                    );
                    context.SaveChanges();
                }
            });
        }

    }
}
