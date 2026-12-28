namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Update
{
    public class UpdatePriceTierCommandHandler(IAppDbContext context)
        : IRequestHandler<UpdatePriceTierCommand, Unit>
    {
        public async Task<Unit> Handle(UpdatePriceTierCommand request, CancellationToken ct)
        {
            var priceTier = await context.PriceTiers
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
            var trimName = request.Name.Trim();

            if (priceTier == null)
            {
                throw new MarketNotFoundException($"Cjenovni razred (ID={request.Id}) nije pronadjen");
            }

            if (!await context.TicketTypes.AnyAsync(x => x.Id == request.TicketTypeId, ct))
            {
                throw new MarketNotFoundException("Tip ulaznice ne postoji");
            }
           
            if (await context.PriceTiers.AnyAsync(x =>
            x.Id != request.Id && 
            x.TicketTypeId == request.TicketTypeId &&
            x.ValidFrom <= request.ValidTo &&
            x.ValidTo >= request.ValidFrom, ct))
            {
                throw new MarketConflictException("Za odabranu ulaznicu vec postoji cijena u tom periodu");
            }

            priceTier.TicketTypeId = request.TicketTypeId;
            priceTier.Name = request.Name.Trim();
            priceTier.ValidFrom = request.ValidFrom;
            priceTier.ValidTo = request.ValidTo;
            priceTier.Price = request.Price;

            await context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
