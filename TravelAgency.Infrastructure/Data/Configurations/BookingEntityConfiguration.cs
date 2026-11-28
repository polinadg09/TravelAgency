using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Infrastructure.Data.Configurations;

public class BookingEntityConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.ToTable("bookings");
        builder.Property<Guid>("TouristId");
        builder.Property<Guid>("TourId");
        builder.HasKey("TouristId", "TourId");
        
        builder.HasOne(x => x.Tourist)
            .WithMany(x => x.Bookings)
            .HasForeignKey("TouristId");
        
        builder.HasOne(x => x.Tour)
            .WithMany(x => x.Bookings)
            .HasForeignKey("TourId");
    }
}
