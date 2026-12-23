namespace Market.Application.Modules.Ticket.TicketTypes.Queries.List
{
    public sealed class ListTicketTypesQuery : BasePagedQuery<ListTicketTypesQueryDto>
    {
        public string? Search { get; init; }
        public bool? IsEnabled { get; init; }

        public string? SortBy { get; init; }

        public bool SortDescending { get; init; }
    }
}
