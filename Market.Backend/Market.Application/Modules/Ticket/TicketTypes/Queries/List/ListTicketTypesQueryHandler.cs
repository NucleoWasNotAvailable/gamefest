namespace Market.Application.Modules.Ticket.TicketTypes.Queries.List
{
    public sealed class ListTicketTypesQueryHandler(IAppDbContext context)
        :IRequestHandler<ListTicketTypesQuery, PageResult<ListTicketTypesQueryDto>>
    {
        public async Task<PageResult<ListTicketTypesQueryDto>> Handle(ListTicketTypesQuery request, CancellationToken ct)
        {
            var query = context.TicketTypes.AsNoTracking();

            if(!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x=> x.Name.Contains(request.Search));
            }
            if (request.IsEnabled is not null)
            {
                query = query.Where(x => x.IsEnabled == request.IsEnabled);
            }
            if(request.SortBy == "validDays")
            {
                if (request.SortDescending)
                {
                    query = query.OrderByDescending(x => x.ValidDays).ThenBy(x=> x.Name);
                }
                else
                {
                    query = query.OrderBy(x => x.ValidDays).ThenBy(x=> x.Name);
                }
            }
            else
            {
                if (request.SortDescending)
                {
                    query = query.OrderByDescending(x => x.Name);
                }
                else
                {
                    query = query.OrderBy(x => x.Name);
                }
            }
            

            var projectedQuery = query
                .Select(x => new ListTicketTypesQueryDto
                {
                    Id = x.Id,
                    Description = x.Description,
                    Name = x.Name,
                    IsEnabled = x.IsEnabled,
                    ValidDays = x.ValidDays
                });
            return await PageResult<ListTicketTypesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
