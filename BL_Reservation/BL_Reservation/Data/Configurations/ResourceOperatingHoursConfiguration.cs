using BL_Reservation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Reservation.Data.Configurations
{
    public class ResourceOperatingHoursConfiguration : IEntityTypeConfiguration<ResourceOperatingHours>
    {
        public void Configure(EntityTypeBuilder<ResourceOperatingHours> builder)
        {
            builder.ToTable("ResourceOperatingHours");

            builder.HasKey(oh => oh.Id);

            // One schedule rule per day of week per resource
            builder.HasIndex(oh => new { oh.ResourceId, oh.DayOfWeek })
                .IsUnique();

            builder.HasOne(oh => oh.Resource)
                .WithMany(r => r.OperatingHours)
                .HasForeignKey(oh => oh.ResourceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
