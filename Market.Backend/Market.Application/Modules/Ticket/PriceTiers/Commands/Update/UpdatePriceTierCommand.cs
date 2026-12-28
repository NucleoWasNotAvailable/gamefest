namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Update
{
    public class UpdatePriceTierCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public required int TicketTypeId { get; set; }
        public required string Name { get; set; }
        public required DateOnly ValidFrom { get; set; }
        public required DateOnly ValidTo { get; set; }
        public required decimal Price { get; set; }
    }
}
