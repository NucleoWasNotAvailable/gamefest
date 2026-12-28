namespace Market.Application.Modules.Ticket.PriceTiers.Queries.List
{
    public sealed class ListPriceTiersQueryHandler(IAppDbContext context)
        : IRequestHandler<ListPriceTiersQuery, PageResult<ListPriceTiersQueryDto>>
    {
        public async Task<PageResult<ListPriceTiersQueryDto>> Handle(ListPriceTiersQuery request, CancellationToken ct)
        {
            var query = context.PriceTiers.AsNoTracking();

            if (request.TicketTypeId is not null)
            {
                query = query.Where(x => x.TicketTypeId == request.TicketTypeId);
            }

            // Id is the last sort key, so rows with equal values keep a stable order between pages
            query = (request.SortBy, request.SortDescending) switch
            {
                ("name", false) => query.OrderBy(x => x.Name).ThenBy(x => x.Id),
                ("name", true) => query.OrderByDescending(x => x.Name).ThenBy(x => x.Id),
                ("price", false) => query.OrderBy(x => x.Price).ThenBy(x => x.Id),
                ("price", true) => query.OrderByDescending(x => x.Price).ThenBy(x => x.Id),
                (_, true) => query.OrderByDescending(x => x.ValidFrom).ThenBy(x => x.Id),
                _ => query.OrderBy(x => x.ValidFrom).ThenBy(x => x.Id)
            };

            var projectedQuery = query
                .Select(x => new ListPriceTiersQueryDto
                {
                    Id = x.Id,
                    TicketTypeId = x.TicketTypeId,
                    TicketTypeName = x.TicketType!.Name,
                    Name = x.Name,
                    ValidFrom = x.ValidFrom,
                    ValidTo = x.ValidTo,
                    Price = x.Price
                });

            return await PageResult<ListPriceTiersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
