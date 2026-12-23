namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Delete
{
    public class DeleteTicketTypeCommand : IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}
