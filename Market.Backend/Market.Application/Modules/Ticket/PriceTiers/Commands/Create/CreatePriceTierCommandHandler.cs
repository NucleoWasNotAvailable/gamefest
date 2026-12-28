using Market.Domain.Entities.Ticket;

namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Create
{
    public class CreatePriceTierCommandHandler(IAppDbContext context)
    : IRequestHandler<CreatePriceTierCommand, int>
    {
        public async Task<int> Handle(CreatePriceTierCommand request, CancellationToken ct)
        {
            if (!await context.TicketTypes.AnyAsync(x => x.Id == request.TicketTypeId, ct))
            {
                throw new MarketNotFoundException("Tip ulaznice ne postoji");
            }

            if (await context.PriceTiers.AnyAsync(x =>
            x.TicketTypeId == request.TicketTypeId &&
            x.ValidFrom <= request.ValidTo &&
            x.ValidTo >= request.ValidFrom, ct))
            {
                throw new MarketConflictException("Za odabranu ulaznicu vec postoji cijena u tom periodu");
            }


            var priceTier = new PriceTierEntity
            {
                Name = request.Name.Trim(),
                ValidTo = request.ValidTo,
                ValidFrom = request.ValidFrom,
                Price = request.Price,
                TicketTypeId = request.TicketTypeId

            };

            context.PriceTiers.Add(priceTier);
            await context.SaveChangesAsync(ct);

            return priceTier.Id;
        }

    }
}
