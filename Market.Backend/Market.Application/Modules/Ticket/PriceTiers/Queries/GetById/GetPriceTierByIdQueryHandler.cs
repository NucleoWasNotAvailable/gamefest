namespace Market.Application.Modules.Ticket.PriceTiers.Queries.GetById
{
    public class GetPriceTierByIdQueryHandler(IAppDbContext context)
        : IRequestHandler<GetPriceTierByIdQuery, GetPriceTierByIdQueryDto>
    {
        public async Task<GetPriceTierByIdQueryDto> Handle(GetPriceTierByIdQuery request, CancellationToken ct)
        {
            var priceTier = await context.PriceTiers
                .Where(x => x.Id == request.Id)
                .Select(x => new GetPriceTierByIdQueryDto
                {
                    Id = x.Id,
                    TicketTypeId = x.TicketTypeId,
                    TicketTypeName = x.TicketType!.Name,
                    Name = x.Name,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                    Price = x.Price
                })
                .FirstOrDefaultAsync(ct);

            if (priceTier == null)
            {
                throw new MarketNotFoundException($"Cjenovni razred (ID={request.Id}) nije pronadjen");
            }

            return priceTier;
        }
    }
}
