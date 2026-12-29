using ExpensesTracker.Application.Models;
using FluentValidation;

namespace ExpensesTracker.Application.Validation
{
    public class CreateHouseholdInvitationCommandValidator : AbstractValidator<CreateHouseholdInvitationCommand>
    {
        public CreateHouseholdInvitationCommandValidator()
        {
            this.RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(254)
                .EmailAddress();
        }
    }
}
