using Market.Domain.Entities.Ticket;

namespace Market.Infrastructure.Database.Configurations.Ticket
{
    public class TicketTypeConfiguration : IEntityTypeConfiguration<TicketTypeEntity>
    {
        public void Configure(EntityTypeBuilder<TicketTypeEntity> builder)
        {
            builder
                .ToTable("TicketTypes");

            builder
                .Property(x => x.Name)
                .HasMaxLength(TicketTypeEntity.Constraints.NameMaxLength);

            builder
                .Property(x => x.Description)
                .HasMaxLength(TicketTypeEntity.Constraints.DescriptionMaxLength);

            builder
                .HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
        }
    }
}
