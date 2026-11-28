using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Infrastructure.Data.Configurations;

public class TouristEntityConfiguration : IEntityTypeConfiguration<TouristEntity>
{
    public void Configure(EntityTypeBuilder<TouristEntity> builder)
    {
        builder.ToTable("tourists");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.PassportData).IsUnique();

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasOne(x => x.User)
            .WithOne(x => x.Tourist)
            .HasForeignKey<TouristEntity>(x => x.Id);
    }
}
