using ExpensesTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpensesTracker.Infrastructure.Persistence.Configurations
{
    public class HouseholdInvitationConfiguration : IEntityTypeConfiguration<HouseholdInvitation>
    {
        public void Configure(EntityTypeBuilder<HouseholdInvitation> entity)
        {
            entity.ToTable(nameof(HouseholdInvitation));

            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Household)
                .WithMany(x => x.HouseholdInvitations)
                .HasForeignKey(x => x.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(x => x.Email)
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(x => x.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            entity.HasIndex(x => x.TokenHash)
                .IsUnique();
        }
    }
}
