using Market.Domain.Common;
using Market.Domain.Entities.Festival;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Ticket
{
    public class TicketDayEntity : BaseEntity
    {
        public int TicketId { get; set; }
        public required int FestivalDayId { get; set; }

        // Navigation properties (not database columns)
        public TicketEntity? Ticket { get; set; }
        public FestivalDayEntity? FestivalDay { get; set; }
    }
}
