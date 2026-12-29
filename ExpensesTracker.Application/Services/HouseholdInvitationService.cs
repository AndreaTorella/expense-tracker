using ExpensesTracker.Application.Models;
using ExpensesTracker.Application.Repositories;
using ExpensesTracker.Domain.Entities;
using FluentValidation;
using System.Security.Cryptography;
using System.Text;

namespace ExpensesTracker.Application.Services
{
    public class HouseholdInvitationService : IHouseholdInvitationService
    {
        private readonly IHouseholdInvitationRepository householdInvitationRepository;
        private readonly ICurrentUserService currentUserService;
        private readonly IValidator<CreateHouseholdInvitationCommand> validator;

        public HouseholdInvitationService(
            IHouseholdInvitationRepository householdInvitationRepository,
            ICurrentUserService currentUserService,
            IValidator<CreateHouseholdInvitationCommand> validator)
        {
            this.householdInvitationRepository = householdInvitationRepository ?? throw new ArgumentNullException(nameof(householdInvitationRepository));
            this.currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public async Task<HouseholdInvitationResult> CreateInvitationAsync(
            CreateHouseholdInvitationCommand createHouseholdInvitationCommand)
        {
            ArgumentNullException.ThrowIfNull(createHouseholdInvitationCommand);
            await this.validator.ValidateAndThrowAsync(createHouseholdInvitationCommand);

            var householdId = this.currentUserService.HouseholdId;

            byte[] tokenBytes = RandomNumberGenerator.GetBytes(32);
            string token = Convert.ToHexString(tokenBytes);

            byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            string tokenHash = Convert.ToHexString(hashBytes);

            var now = DateTime.UtcNow;

            var invitation = new HouseholdInvitation
            {
                Email = createHouseholdInvitationCommand.Email,
                HouseholdId = householdId,
                TokenHash = tokenHash,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.AddHours(24),
                UsedAtUtc = null
            };

            await this.householdInvitationRepository.AddInvitationAsync(invitation);
            await this.householdInvitationRepository.SaveChangesAsync();


            return new HouseholdInvitationResult
            {
                Email = invitation.Email,
                Token = token, //return the original token not the hash
                ExpiresAtUtc = invitation.ExpiresAtUtc
            };
        }
    }
}
