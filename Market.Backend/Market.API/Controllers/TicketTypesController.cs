using Market.Application.Modules.Festival.FestivalDays.Commands.Create;
using Market.Application.Modules.Ticket.TicketTypes.Commands.Create;
using Market.Shared.Constants;

namespace Market.API.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class TicketTypesController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy =PolicyNames.Admin)]
        public async Task<ActionResult<int>> CreateTicketType(CreateTicketTypeCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);
            return Ok(new { id });
        }
    }
}
