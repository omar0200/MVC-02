using GymManagment.DAL.Models;
using Microsoft.EntityFrameworkCore;
using MVC_01.FluentConfigurations;
using MVC_01.Models;

namespace GymManagment.DAL.Context
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost; Database=GymDB; Trusted_Connection =true; " +
                "TrustServerCertificate = true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            modelBuilder.ApplyConfiguration(new planConfg());
        }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions{ get; set; }
        public DbSet<Trainer> Trainers{ get; set; }
        public DbSet<Category> categories  { get; set; }
        public DbSet<Member> Members{ get; set; }
        
    }
}
