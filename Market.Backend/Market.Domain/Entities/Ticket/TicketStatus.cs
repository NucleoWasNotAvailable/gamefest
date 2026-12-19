using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Ticket
{
    public enum TicketStatus
    {
        Reserved = 1,
        Active = 2,
        Expired = 3,
        Cancelled = 4

    }
}
