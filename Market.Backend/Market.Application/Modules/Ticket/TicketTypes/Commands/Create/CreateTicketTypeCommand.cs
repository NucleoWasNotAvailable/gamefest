namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Create
{
    public class CreateTicketTypeCommand : IRequest<int>
    {
        public required string Name { get; set; }
        public required bool IsEnabled { get; set; }
        public required int ValidDays { get; set; }
        public string? Description { get; set; }
    }
}
