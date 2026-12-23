namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Update
{
    public class UpdateTicketTypeCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required int  ValidDays { get; set; }
        public required bool IsEnabled { get; set; }
        
    }
}
