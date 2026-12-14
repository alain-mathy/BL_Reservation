using BL_Reservation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Reservation.Data.Configurations
{
    public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.ToTable("Resources");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(r => r.Description)
                .HasMaxLength(1000);

            builder.Property(r => r.Type)
                .IsRequired();

            builder.Property(r => r.ImageUrl).HasMaxLength(500);
            builder.Property(r => r.Location).HasMaxLength(200);
            builder.Property(r => r.Identifier).HasMaxLength(100);

            builder.HasIndex(r => r.Type);
            builder.HasIndex(r => r.IsActive);
        }
    }
}
