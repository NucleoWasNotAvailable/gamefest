using Market.Domain.Common;

namespace Market.Domain.Entities.Ticket
{
    public class PriceTierEntity : BaseEntity
    {
        public int TicketTypeId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidTo { get; set; }
        
        public decimal Price { get; set; }

        public TicketTypeEntity? TicketType { get; set; }

        public static class Constraints
        {
            public const int NameMaxLength = 200;
            public const decimal MinPrice = 0.01m;
        }

    }
}
