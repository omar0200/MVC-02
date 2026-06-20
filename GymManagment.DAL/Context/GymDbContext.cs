using GymManagment.DAL.Models;
using Microsoft.EntityFrameworkCore;
using MVC_01.FluentConfigurations;
using MVC_01.Models;
using System.Reflection;

namespace GymManagment.DAL.Context
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext>options):base(options) { 
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions{ get; set; }
        public DbSet<Trainer> Trainers{ get; set; }
        public DbSet<Category> categories  { get; set; }
        public DbSet<Member> Members{ get; set; }
        public DbSet<MemberShip> Membership{ get; set; }
        public DbSet<Booking> bookings{ get; set; }
        public DbSet<HealthRecord> healthRecords{ get; set; }
        
    }
}
