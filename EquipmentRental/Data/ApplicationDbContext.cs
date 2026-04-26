using EquipmentRental.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Data
{
    /// <summary>
    /// Главен контекст на базата данни за системата Equipment Rental.
    /// Използва стандартен DbContext (без ASP.NET Identity).
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet-ове за всяка таблица
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EquipmentItem> EquipmentItems { get; set; }
        public DbSet<RentalRequest> RentalRequests { get; set; }
        public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Връзка много-към-много: RentalRequest <-> EquipmentItem чрез RentalRequestItem
            modelBuilder.Entity<RentalRequestItem>()
                .HasOne(ri => ri.RentalRequest)
                .WithMany(r => r.RentalRequestItems)
                .HasForeignKey(ri => ri.RentalRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RentalRequestItem>()
                .HasOne(ri => ri.EquipmentItem)
                .WithMany(e => e.RentalRequestItems)
                .HasForeignKey(ri => ri.EquipmentItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Уникален индекс на потребителско име
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();
        }
    }
}
