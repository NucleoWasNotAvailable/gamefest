using Market.Domain.Entities.Ticket;

namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Update
{
    public class UpdatePriceTierCommandValidator : AbstractValidator<UpdatePriceTierCommand>
    {
        public UpdatePriceTierCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj");

            RuleFor(x => x.Name)
           .NotEmpty().WithMessage("Naziv Cjenovnog ranga je obavezan")
           .MaximumLength(PriceTierEntity.Constraints.NameMaxLength)
           .WithMessage($"Naziv cjenovnog ranga karte moze imati najvise {PriceTierEntity.Constraints.NameMaxLength} znakova!");

            RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(PriceTierEntity.Constraints.MinPrice).WithMessage($"Cijena karte mora biti minimalno {PriceTierEntity.Constraints.MinPrice} BAM");

            RuleFor(x => x.ValidFrom).NotEmpty().WithMessage("Datum pocetka vazenja karte je obavezan");

            RuleFor(x => x.ValidFrom)
            .LessThanOrEqualTo(x => x.ValidTo)
            .WithMessage(x=> $"Datum pocetka vazenja karte {x.ValidFrom:dd.MM.yyyy} ne moze biti veci od datuma kraja vazenja karte {x.ValidTo:dd.MM.yyyy}");

            RuleFor(x => x.TicketTypeId)
            .GreaterThanOrEqualTo(1).WithMessage("Tip karte mora biti odabran!");
        }
    }
}
