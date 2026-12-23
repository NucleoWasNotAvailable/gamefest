namespace Market.Application.Modules.Ticket.TicketTypes.Queries.GetById
{
    public class GetTicketTypeByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetTicketTypeByIdQuery, GetTicketTypeByIdQueryDto>
    {
        public async Task<GetTicketTypeByIdQueryDto> Handle(GetTicketTypeByIdQuery request, CancellationToken ct)
        {
            var ticketType = await context.TicketTypes
                .Where(x => x.Id == request.Id)
                .Select(c => new GetTicketTypeByIdQueryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ValidDays = c.ValidDays,
                    IsEnabled = c.IsEnabled
                }).FirstOrDefaultAsync(ct);

            if(ticketType == null)
            {
                throw new MarketNotFoundException($"Tip karte sa id=({request.Id}) nije pronadjen");
            }
            return ticketType;
        }
    }
}
