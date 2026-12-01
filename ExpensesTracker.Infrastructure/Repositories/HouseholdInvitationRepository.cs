using ExpensesTracker.Application.Repositories;
using ExpensesTracker.Domain.Entities;
using ExpensesTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExpensesTracker.Infrastructure.Repositories
{
    public class HouseholdInvitationRepository : IHouseholdInvitationRepository
    {
        private readonly ExpenseTrackerDbContext context;

        public HouseholdInvitationRepository(ExpenseTrackerDbContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<HouseholdInvitation?> GetInvitationByTokenHashAsync(string tokenHash)
        {
            return await this.context.HouseholdInvitations
                .SingleOrDefaultAsync(x => x.TokenHash == tokenHash);
        }

        public async Task AddInvitationAsync(HouseholdInvitation householdInvitation)
        {
            ArgumentNullException.ThrowIfNull(householdInvitation);

            await this.context.HouseholdInvitations.AddAsync(householdInvitation);
        }

        public async Task SaveChangesAsync()
        {
            await this.context.SaveChangesAsync();
        }
    }
}
