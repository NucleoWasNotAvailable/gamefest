using Market.Domain.Entities.Ticket;

namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Update
{
    public class UpdateTicketTypeCommandValidator : AbstractValidator<UpdateTicketTypeCommand>
    {
        public UpdateTicketTypeCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);

            RuleFor(x => x.Name)
             .NotEmpty().WithMessage("Naziv karte je obavezan!")
             .MaximumLength(TicketTypeEntity.Constraints.NameMaxLength)
             .WithMessage($"Naziv karte moze imati najvise {TicketTypeEntity.Constraints.NameMaxLength} znakova!");

            RuleFor(x => x.Description)
            .MaximumLength(TicketTypeEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis karte moze imati najvise {TicketTypeEntity.Constraints.DescriptionMaxLength} znakova!");

            RuleFor(x => x.ValidDays)
            .GreaterThanOrEqualTo(TicketTypeEntity.Constraints.MinValidDays).WithMessage($"Broj dana karte mora biti najmanje {TicketTypeEntity.Constraints.MinValidDays} dana");


        }
    }
}
