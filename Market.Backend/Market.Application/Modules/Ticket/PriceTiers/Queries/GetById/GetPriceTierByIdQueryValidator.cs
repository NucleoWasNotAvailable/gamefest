namespace Market.Application.Modules.Ticket.PriceTiers.Queries.GetById
{
    public class GetPriceTierByIdQueryValidator : AbstractValidator<GetPriceTierByIdQuery>
    {
        public GetPriceTierByIdQueryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj");
        }
    }
}
