namespace ExpensesTracker.Domain.Entities
{
    public class HouseholdInvitation
    {
        public int Id { get; set; }

        public int HouseholdId { get; set; }
        public Household Household { get; set; } = null!;

        public string Email { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? UsedAtUtc { get; set; }

        public bool IsUsed => UsedAtUtc.HasValue;
    }
}
