using BL_Reservation.Entities;
using BL_Reservation.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Reservation.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);


            builder.Property(r => r.Description)
                .HasMaxLength(250);

            builder.HasIndex(r => r.Name)
                .IsUnique();

            builder.HasData(
                new Role
                {
                    Id = (int)UserRole.Admin,
                    Name = nameof(UserRole.Admin),
                    Description = "Full system access and resource management"
                },
                new Role
                {
                    Id = (int)UserRole.User,
                    Name = nameof(UserRole.User),
                    Description = "Standard user able to book resources"
                }
            );
        }
    }
}