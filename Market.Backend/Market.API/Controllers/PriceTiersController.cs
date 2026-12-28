using Market.Application.Modules.Ticket.PriceTiers.Commands.Create;
using Market.Application.Modules.Ticket.PriceTiers.Queries.GetById;
using Market.Shared.Constants;

namespace Market.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PriceTiersController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy = PolicyNames.Admin)]
        public async Task<ActionResult<int>> Create(CreatePriceTierCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = PolicyNames.Admin)]
        public async Task<GetPriceTierByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            return await sender.Send(new GetPriceTierByIdQuery { Id = id }, ct);
        }
    }
}
