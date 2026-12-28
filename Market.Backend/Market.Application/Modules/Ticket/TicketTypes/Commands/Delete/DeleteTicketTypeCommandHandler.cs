namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Delete
{
    public class DeleteTicketTypeCommandHandler(IAppDbContext context, IAppCurrentUser appCurrentUser)
        :IRequestHandler<DeleteTicketTypeCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteTicketTypeCommand request, CancellationToken ct)
        {
            if (!appCurrentUser.IsAdmin)
                throw new MarketForbiddenException("Samo admin moze obrisati tip karte");

            var ticketType = await context.TicketTypes
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (ticketType == null)
                throw new MarketNotFoundException($"Tip karte (ID={request.Id}) nije pronadjen");

            if (await context.Tickets.AnyAsync(x => x.TicketTypeId == request.Id, ct))
            {
                throw new MarketConflictException($"Tip karte {ticketType.Name} ima izdate karte i ne moze se obrisati. Mozete ga samo iskljuciti.");
            }
            if (await context.PriceTiers.AnyAsync(x => x.TicketTypeId == request.Id, ct))
            {
                throw new MarketConflictException($"Ulaznica vec ima cjenovni rang, treba prvo obrisati cjenovni rang");
            }

            context.TicketTypes.Remove(ticketType);
            await context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
