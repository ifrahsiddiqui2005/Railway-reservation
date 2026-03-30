using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RailwaySystem.Web.Models;

namespace RailwaySystem.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Station> Stations { get; set; }
        public DbSet<Train> Trains { get; set; }
        public DbSet<RouteMaster> Routes { get; set; }
        public DbSet<TrainSchedule> Schedules { get; set; }
        public DbSet<FareRule> FareRules { get; set; }
        public DbSet<DayMaster> DayMasters { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<PassengerDetail> PassengerDetails { get; set; }
        public DbSet<Cancellation> Cancellations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            // Seed Admin Role and User could be done here or in a separate seeder
        }
    }
}
