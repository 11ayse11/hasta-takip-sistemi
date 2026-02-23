using HastaTakip.Backend.Data.Entities;
using Microsoft.EntityFrameworkCore;


namespace HastaTakip.Backend.Data
{
    public class HastaTakipDbContext : DbContext
    {
        public HastaTakipDbContext(DbContextOptions<HastaTakipDbContext> options)
            : base(options)
        {
        }
        public DbSet<Patient> Patients => Set<Patient>();

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.TcKimlikNo)
                .IsUnique();
        }
    }
}
