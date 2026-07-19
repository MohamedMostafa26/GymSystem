using GymSystemDAL.Configrition;
using GymSystemDAL.Models.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymSystemDAL.Context
{
    public class GymdbContext : DbContext
    {


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("server=.;database=GymDb;trusted_Connection=true;trustservercertificate=true");
        //}

        public GymdbContext(DbContextOptions<GymdbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Plan> Plans { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Membership> Memberships { get; set; }


    }
}
