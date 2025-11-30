using Microsoft.EntityFrameworkCore;

namespace RecurmentPageWebAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Nationality> Nationalities { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Arrival> Arrivals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // العلاقات
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Client)
                .WithMany(c => c.Contracts)
                .HasForeignKey(c => c.ClientId);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Worker)
                .WithMany(w => w.Contracts)
                .HasForeignKey(c => c.WorkerId);

            modelBuilder.Entity<Arrival>()
                .HasOne(a => a.Contract)
                .WithMany(c => c.Arrivals)
                .HasForeignKey(a => a.ContractId);

            modelBuilder.Entity<Worker>()
                .HasOne(w => w.Job)
                .WithMany(j => j.Workers)
                .HasForeignKey(w => w.JobId);

            modelBuilder.Entity<Worker>()
                .HasOne(w => w.Nationality)
                .WithMany(n => n.Workers)
                .HasForeignKey(w => w.NationalityId);
        }
    }
}
