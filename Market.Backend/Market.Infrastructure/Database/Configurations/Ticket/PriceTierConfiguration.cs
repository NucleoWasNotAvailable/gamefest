using Market.Domain.Entities.Ticket;

namespace Market.Infrastructure.Database.Configurations.Ticket
{
    public class PriceTierConfiguration : IEntityTypeConfiguration<PriceTierEntity>
    {
        public void Configure(EntityTypeBuilder<PriceTierEntity> builder)
        {
            builder
                .ToTable("PriceTiers");

            builder
                .Property(x => x.Name)
                .HasMaxLength(PriceTierEntity.Constraints.NameMaxLength);

            builder
                .HasOne(x => x.TicketType)
                .WithMany()
                .HasForeignKey(x => x.TicketTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
