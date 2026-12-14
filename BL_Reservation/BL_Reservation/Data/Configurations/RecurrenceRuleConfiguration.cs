using BL_Reservation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Reservation.Data.Configurations
{
    public class RecurrenceRuleConfiguration : IEntityTypeConfiguration<RecurrenceRule>
    {
        public void Configure(EntityTypeBuilder<RecurrenceRule> builder)
        {
            builder.ToTable("RecurrenceRules");

            builder.HasKey(rr => rr.Id);

            builder.Property(rr => rr.Frequency)
                .IsRequired();

            builder.Property(rr => rr.Interval)
                .IsRequired()
                .HasDefaultValue(1);
        }
    }
}
