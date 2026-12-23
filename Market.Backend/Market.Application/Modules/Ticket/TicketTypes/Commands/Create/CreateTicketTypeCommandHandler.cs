using Market.Domain.Entities.Ticket;

namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Create
{
    public class CreateTicketTypeCommandHandler(IAppDbContext context)
        :IRequestHandler<CreateTicketTypeCommand, int>
    {
        public async Task<int> Handle(CreateTicketTypeCommand request, CancellationToken ct)
        {
            var trimName = request.Name.Trim();
            var brojDana = await context.FestivalDays.CountAsync(ct);
           
            if (await context.TicketTypes.AnyAsync(x => x.Name == trimName, ct))
            {
                throw new MarketConflictException($"Karta sa imenom {trimName} vec postoji!");
            }

            if (request.ValidDays > brojDana)
            {
                throw new MarketConflictException($"Karta ne moze trajati duze od festivala. Moze trajati najvise {brojDana} dana");
            }

            
            var ticketType = new TicketTypeEntity
            {
                Name = trimName,
                Description = request.Description,
                IsEnabled = request.IsEnabled,
                ValidDays = request.ValidDays
            };

            context.TicketTypes.Add(ticketType);
            await context.SaveChangesAsync(ct);

            return ticketType.Id;
        }
    }
}
