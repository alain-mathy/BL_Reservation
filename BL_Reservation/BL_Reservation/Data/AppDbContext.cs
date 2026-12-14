using BL_Reservation.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BL_Reservation.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Resource> Resources => Set<Resource>();
        public DbSet<ResourceOperatingHours> ResourceOperatingHours => Set<ResourceOperatingHours>();
        public DbSet<RecurrenceRule> RecurrenceRules => Set<RecurrenceRule>();
        public DbSet<Reservation> Reservations => Set<Reservation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
