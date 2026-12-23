using Market.Domain.Common;

namespace Market.Domain.Entities.Ticket
{
    public class TicketTypeEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsEnabled { get; set; } = true;
        public int ValidDays { get; set; }

        public static class Constraints
        {
            public const int NameMaxLength= 200;
            public const int DescriptionMaxLength = 200;
            public const int MinValidDays = 1;
        }
    }
}
