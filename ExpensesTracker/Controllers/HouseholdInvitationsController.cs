using AutoMapper;
using ExpensesTracker.Application.Models;
using ExpensesTracker.Application.Services;
using ExpensesTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpensesTracker.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HouseholdInvitationsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IHouseholdInvitationService householdInvitationService;

        public HouseholdInvitationsController(
            IMapper mapper,
            IHouseholdInvitationService householdInvitationService)
        {
            this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            this.householdInvitationService = householdInvitationService ?? throw new ArgumentNullException(nameof(householdInvitationService));
        }

        [HttpPost]
        public async Task<ActionResult<HouseholdInvitationDto>> CreateInvitationAsync(
            [FromBody] CreateHouseholdInvitationDto createHouseholdInvitationDto)
        {
            var createHouseholdInvitationCommand = this.mapper.Map<CreateHouseholdInvitationCommand>(createHouseholdInvitationDto);

            var invitationResult = await this.householdInvitationService.CreateInvitationAsync(createHouseholdInvitationCommand);

            var response = this.mapper.Map<HouseholdInvitationDto>(invitationResult);

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}
