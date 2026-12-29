namespace ExpensesTracker.Application.Models
{
    public class HouseholdInvitationResult
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
