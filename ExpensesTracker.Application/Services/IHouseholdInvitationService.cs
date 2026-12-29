using ExpensesTracker.Application.Models;

namespace ExpensesTracker.Application.Services
{
    public interface IHouseholdInvitationService
    {
        Task<HouseholdInvitationResult> CreateInvitationAsync(
            CreateHouseholdInvitationCommand createHouseholdInvitationCommand);
    }
}
