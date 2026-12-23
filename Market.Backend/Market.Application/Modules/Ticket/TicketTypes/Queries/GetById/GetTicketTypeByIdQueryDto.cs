namespace Market.Application.Modules.Ticket.TicketTypes.Queries.GetById
{
    public class GetTicketTypeByIdQueryDto
    {
        public required int Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required bool IsEnabled { get; set; }

        public required int ValidDays { get; set; }

    }
}
