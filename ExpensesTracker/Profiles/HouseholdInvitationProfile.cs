using AutoMapper;
using ExpensesTracker.Application.Models;
using ExpensesTracker.Models;

namespace ExpensesTracker.Profiles
{
    public class HouseholdInvitationProfile : Profile
    {
        public HouseholdInvitationProfile()
        {
            this.CreateMap<CreateHouseholdInvitationDto, CreateHouseholdInvitationCommand>();
            this.CreateMap<HouseholdInvitationResult, HouseholdInvitationDto>();
        }
    }
}
