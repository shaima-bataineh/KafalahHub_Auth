using KafalaHub.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KafalaHub.infra.Data.Configurations
{
    public class BeneficiaryNeedConfiguration : IEntityTypeConfiguration<BeneficiaryNeed>
    {
        public void Configure(EntityTypeBuilder<BeneficiaryNeed> builder)
        {
            builder.HasKey(bn => new { bn.BeneficiaryId, bn.NeedCategoryId });

            builder.HasOne(bn => bn.Beneficiary)
                   .WithMany(b => b.BeneficiaryNeeds)
                   .HasForeignKey(bn => bn.BeneficiaryId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(bn => bn.NeedCategory)
                   .WithMany(nc => nc.BeneficiaryNeeds)
                   .HasForeignKey(bn => bn.NeedCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
