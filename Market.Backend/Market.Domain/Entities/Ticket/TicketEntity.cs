using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Ticket
{
    public class TicketEntity : BaseEntity
    {
        public string? HolderName { get; set; }
        public string? QrCode { get; set; }
        public DateTime? ReservedUntilUtc { get; set; }
        public int? OrderItemId { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Reserved;
        public required int MarketUserId { get; set; }
        public required int TicketTypeId { get; set; }

        public MarketUserEntity? MarketUser { get; set; }
        public OrderItemEntity? OrderItem { get; set; }
        public TicketTypeEntity? TicketType { get; set; }
        public ICollection<TicketDayEntity> Days { get; private set; } = new List<TicketDayEntity>();

        public static class Constraints
        {
            public const int HolderNameMaxLength = 250;
            public const int QrCodeMaxLength = 50;
        }
    }
}
