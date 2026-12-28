namespace Market.Application.Modules.Ticket.PriceTiers.Queries.GetById
{
    public class GetPriceTierByIdQueryDto
    {
        public required int Id { get; set; }
        public required int TicketTypeId { get; set; }
        public required string TicketTypeName { get; set; }
        public required string Name { get; set; }
        public required DateOnly ValidFrom { get; set; }
        public required DateOnly ValidTo { get; set; }
        public required decimal Price { get; set; }
    }
}
