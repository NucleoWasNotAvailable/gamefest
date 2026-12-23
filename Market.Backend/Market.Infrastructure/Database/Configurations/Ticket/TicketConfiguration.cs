using Market.Domain.Entities.Ticket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Ticket
{
    public class TicketConfiguration : IEntityTypeConfiguration<TicketEntity>
    {
        public void Configure(EntityTypeBuilder<TicketEntity> builder)
        {
            builder
                .ToTable("Tickets");

            builder
                .Property(x => x.HolderName)
                .HasMaxLength(TicketEntity.Constraints.HolderNameMaxLength);

            builder
                .Property(x => x.QrCode)
                .HasMaxLength(TicketEntity.Constraints.QrCodeMaxLength);

            builder
                .HasOne(x => x.OrderItem)
                .WithMany()
                .HasForeignKey(x => x.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(x => x.MarketUser)
                .WithMany()
                .HasForeignKey(x => x.MarketUserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasOne(x => x.TicketType)
                .WithMany()
                .HasForeignKey(x => x.TicketTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasIndex(x => x.QrCode)
                .IsUnique()
                .HasFilter("[QrCode] IS NOT NULL AND [IsDeleted] = 0");
        }
    }
}
