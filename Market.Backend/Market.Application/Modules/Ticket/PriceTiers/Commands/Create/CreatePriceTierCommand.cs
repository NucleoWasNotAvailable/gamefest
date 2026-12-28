namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Create
{
    public class CreatePriceTierCommand : IRequest<int>
    {
        public required int TicketTypeId { get; set; }
        public required string Name { get; set; }
        public required DateOnly ValidFrom { get; set; }
        public required DateOnly ValidTo { get; set; }
        public required decimal Price { get; set; }

    }
}
