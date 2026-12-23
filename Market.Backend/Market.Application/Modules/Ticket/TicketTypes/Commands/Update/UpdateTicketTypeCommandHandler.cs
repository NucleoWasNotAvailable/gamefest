namespace Market.Application.Modules.Ticket.TicketTypes.Commands.Update
{
    public class UpdateTicketTypeCommandHandler(IAppDbContext context)
        :IRequestHandler<UpdateTicketTypeCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateTicketTypeCommand request, CancellationToken ct)
        {
            var trimName = request.Name.Trim();
            var brojDana = await context.FestivalDays.CountAsync(ct);
            var type = await context.TicketTypes
                .Where(x => x.Id == request.Id)
                .FirstOrDefaultAsync(ct);

            if(type == null)
            {
                throw new MarketNotFoundException($"Tip karte (ID={request.Id}) nije pronadjen");
            }

            if (await context.TicketTypes.AnyAsync(x => x.Id != request.Id && x.Name == trimName, ct))
            {
                throw new MarketConflictException($"Tip karte sa imenom {trimName} vec postoji");
            }
            if (request.ValidDays > brojDana)
            {
                throw new MarketConflictException($"Karta ne moze trajati duze od festivala. Moze trajati najvise {brojDana} dana");
            }

            type.Name = trimName;
            type.Description = request.Description;
            type.IsEnabled = request.IsEnabled;
            type.ValidDays = request.ValidDays;

            await context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
