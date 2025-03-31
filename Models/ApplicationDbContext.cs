using EquipmentService.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentSer.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Device> Devices { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Repair> Repairs { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Warranty> Warranties { get; set; }
        public DbSet<RepairHistory> RepairHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RepairHistory>()
                .HasOne(rh => rh.Device)
                .WithMany(d => d.RepairHistories)
                .HasForeignKey(rh => rh.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RepairHistory>()
                .HasOne(rh => rh.Employee)
                .WithMany(e => e.RepairHistories)
                .HasForeignKey(rh => rh.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction); // Thay đổi hành vi xóa thành NO ACTION

            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Device)
                .WithMany(d => d.Repairs)
                .HasForeignKey(r => r.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Repair>()
                .HasOne(r => r.Employee)
                .WithMany(e => e.Repairs)
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction); // Thay đổi hành vi xóa thành NO ACTION
        }
    }
}
