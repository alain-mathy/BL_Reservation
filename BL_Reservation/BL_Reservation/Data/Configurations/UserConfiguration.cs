using BL_Reservation.Entities;
using BL_Reservation.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Security.Cryptography;
using System.Text;

namespace BL_Reservation.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(u => u.ImageUrl).HasMaxLength(500);
            builder.Property(u => u.Street).HasMaxLength(200);
            builder.Property(u => u.HouseNumber).HasMaxLength(20);
            builder.Property(u => u.PostalCode).HasMaxLength(20);
            builder.Property(u => u.City).HasMaxLength(100);
            builder.Property(u => u.VerificationCode).HasMaxLength(6);

            // Global query filter for soft delete
            //builder.HasQueryFilter(u => !u.IsDeleted);

            builder.HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(u => u.Email)
                .IsUnique();

            // Seed Admin user
            string adminPasswordHash = GetDeterministicSnapshotHash("Test1234?");

            builder.HasData(new User
            {
                Id = 1,
                RoleId = (int)UserRole.Admin,
                FirstName = "Admin",
                LastName = "System",
                Email = "admin@admin.com",
                PasswordHash = adminPasswordHash,
                CreatedAt = new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false,
                IsEmailConfirmed = true,
            });
        }

        private static string GetDeterministicSnapshotHash(string password)
        {
            // Deterministic 32-byte salt matching PasswordHasher parameters
            byte[] salt = SHA256.HashData(Encoding.UTF8.GetBytes("StaticSeedSalt_ResourceBooking_2026"));
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 350000, HashAlgorithmName.SHA512, 64);

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
    }
}
