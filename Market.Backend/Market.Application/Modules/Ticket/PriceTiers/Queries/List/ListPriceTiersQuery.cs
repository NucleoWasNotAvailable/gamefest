namespace Market.Application.Modules.Ticket.PriceTiers.Queries.List
{
    public sealed class ListPriceTiersQuery : BasePagedQuery<ListPriceTiersQueryDto>
    {
        public int? TicketTypeId { get; init; }
        public string? SortBy { get; init; }
        public bool SortDescending { get; init; }
    }
}
