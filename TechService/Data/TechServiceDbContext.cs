using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechService.Models;

namespace TechService.Data
{
    public class TechServiceDbContext : DbContext
    {
        public TechServiceDbContext()
        {
        }

        public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<RepairOrder> RepairOrders { get; set; }
        public DbSet<RepairTask> RepairTasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Environment.CurrentDirectory)
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = config.GetConnectionString("DefaultConnection");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RepairOrder>()
                .Property(ro => ro.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<RepairOrder>()
                .HasMany(ro => ro.RepairTasks)
                .WithOne(rt => rt.RepairOrder)
                .HasForeignKey(rt => rt.RepairOrderId);

            modelBuilder.Entity<Device>()
                .HasMany(d => d.RepairOrders)
                .WithOne(ro => ro.Device)
                .HasForeignKey(ro => ro.DeviceId);

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Devices)
                .WithOne(d => d.Customer)
                .HasForeignKey(d => d.CustomerId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
