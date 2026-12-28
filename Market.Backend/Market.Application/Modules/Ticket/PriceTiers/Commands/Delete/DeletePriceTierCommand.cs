namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Delete
{
    public class DeletePriceTierCommand : IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}
