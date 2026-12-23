using Market.Domain.Entities.Ticket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Ticket.TicketTypes.Queries.GetById
{
    public class GetTicketTypeByIdQuery : IRequest<GetTicketTypeByIdQueryDto>
    {
        public int Id { get; set; }
    }
}
