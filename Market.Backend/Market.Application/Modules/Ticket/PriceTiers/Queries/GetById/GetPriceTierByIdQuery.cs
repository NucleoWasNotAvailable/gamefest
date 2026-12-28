namespace Market.Application.Modules.Ticket.PriceTiers.Queries.GetById
{
    public class GetPriceTierByIdQuery : IRequest<GetPriceTierByIdQueryDto>
    {
        public int Id { get; set; }
    }
}
