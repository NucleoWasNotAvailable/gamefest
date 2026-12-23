using Market.Application.Modules.Ticket.TicketTypes.Commands.Create;
using Market.Application.Modules.Ticket.TicketTypes.Commands.Delete;
using Market.Application.Modules.Ticket.TicketTypes.Commands.Update;
using Market.Application.Modules.Ticket.TicketTypes.Queries.GetById;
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
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet("{id:int}")]
        public async Task<GetTicketTypeByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            var ticketType = await sender.Send(new GetTicketTypeByIdQuery { Id = id }, ct);
            return ticketType;
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy =PolicyNames.Admin)]
        public async Task Update(int id, UpdateTicketTypeCommand command, CancellationToken ct)
        {
            command.Id = id;
            await sender.Send(command, ct);
        }


        [HttpDelete("{id:int}")]
        [Authorize(Policy = PolicyNames.Admin)]
        public async Task Delete(int id, CancellationToken ct)
        {
            await sender.Send(new DeleteTicketTypeCommand { Id = id }, ct);
        }
    }
}
