using Market.Domain.Entities.Ticket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Ticket
{
    public class TicketDayConfiguration : IEntityTypeConfiguration<TicketDayEntity>
    {
        public void Configure(EntityTypeBuilder<TicketDayEntity> builder)
        {
            builder
                .ToTable("TicketDays");

            builder
                .HasOne(x => x.Ticket)
                .WithMany(x => x.Days)
                .HasForeignKey(x => x.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(x => x.FestivalDay)
                .WithMany()
                .HasForeignKey(x => x.FestivalDayId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasIndex(x => new { x.TicketId, x.FestivalDayId })
                .IsUnique()
                .HasFilter("[IsDeleted]=0");

        }
    }
}
