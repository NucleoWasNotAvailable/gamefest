namespace Market.Application.Modules.Ticket.PriceTiers.Commands.Delete
{
    public class DeletePriceTierCommandHandler(IAppDbContext context, IAppCurrentUser appCurrentUser)
        : IRequestHandler<DeletePriceTierCommand, Unit>
    {
        public async Task<Unit> Handle(DeletePriceTierCommand request, CancellationToken ct)
        {
            if (!appCurrentUser.IsAdmin)
                throw new MarketForbiddenException("Samo admin moze obrisati cjenovni razred");

            var priceTier = await context.PriceTiers
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (priceTier == null)
                throw new MarketNotFoundException($"Cjenovni razred (ID={request.Id}) nije pronadjen");

            context.PriceTiers.Remove(priceTier);
            await context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
