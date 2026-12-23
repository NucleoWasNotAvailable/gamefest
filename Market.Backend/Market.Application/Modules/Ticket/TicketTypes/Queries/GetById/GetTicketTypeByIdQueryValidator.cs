using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Ticket.TicketTypes.Queries.GetById
{
    public class GetTicketTypeByIdQueryValidator : AbstractValidator<GetTicketTypeByIdQuery>
    {
        public GetTicketTypeByIdQueryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj");
        }
    }
}
