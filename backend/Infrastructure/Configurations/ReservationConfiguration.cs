using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasIndex(x => x.ListingId).IsUnique().HasFilter("\"ClosedAt\" IS NULL");
        builder.HasIndex(x => new { x.BuyerId, x.CreatedAt });
        builder.HasIndex(x => x.ExpiresAt).HasFilter("\"ClosedAt\" IS NULL");
    }
}
