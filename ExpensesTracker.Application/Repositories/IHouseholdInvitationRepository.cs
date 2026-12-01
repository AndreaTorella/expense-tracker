using ExpensesTracker.Domain.Entities;

namespace ExpensesTracker.Application.Repositories
{
    public interface IHouseholdInvitationRepository
    {
        Task AddInvitationAsync(HouseholdInvitation householdInvitation);
        Task<HouseholdInvitation?> GetInvitationByTokenHashAsync(string tokenHash);
        Task SaveChangesAsync();
    }
}
