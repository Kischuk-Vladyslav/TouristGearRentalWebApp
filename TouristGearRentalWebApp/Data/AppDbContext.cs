using Microsoft.EntityFrameworkCore;
using TouristGearRentalWebApp.Enums;
using TouristGearRentalWebApp.Models;

namespace TouristGearRentalWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<GearItem> GearItems { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Rental> Rentals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GearItem>(entity =>
            {
                entity.Property(g => g.DailyRentalPrice).HasPrecision(10, 2);
                entity.Property(g => g.MarketPrice).HasPrecision(12, 2);

                entity.HasOne(g => g.Category)
                      .WithMany(c => c.GearItems)
                      .HasForeignKey(g => g.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(c => c.Email).IsUnique();
            });

            modelBuilder.Entity<Rental>(entity =>
            {
                entity.Property(r => r.BasePrice).HasPrecision(12, 2);
                entity.Property(r => r.DiscountAmount).HasPrecision(12, 2);
                entity.Property(r => r.DepositAmount).HasPrecision(12, 2);
                entity.Property(r => r.LateFee).HasPrecision(12, 2);
                entity.Property(r => r.TotalPrice).HasPrecision(12, 2);

                entity.HasOne(r => r.Customer)
                      .WithMany(c => c.Rentals)
                      .HasForeignKey(r => r.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r => r.GearItem)
                      .WithMany(g => g.Rentals)
                      .HasForeignKey(r => r.GearItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Намети", Description = "Туристичні та експедиційні намети" },
                new Category { Id = 2, Name = "Спальники", Description = "Літні, демісезонні та зимові спальні мішки" },
                new Category { Id = 3, Name = "Рюкзаки", Description = "Трекінгові рюкзаки від 45 до 90 літрів" },
                new Category { Id = 4, Name = "Кухня та пальники", Description = "Газові пальники, казанки та термоси" }
            );

            modelBuilder.Entity<GearItem>().HasData(
                new GearItem
                {
                    Id = 1,
                    Name = "Намет Terra Incognita Alfa 2",
                    CategoryId = 1,
                    DailyRentalPrice = 250m,
                    MarketPrice = 6000m,
                    RentalCount = 4,
                    Status = GearItemStatus.Available
                },
                new GearItem
                {
                    Id = 2,
                    Name = "Спальник Deuter Orbit -5",
                    CategoryId = 2,
                    DailyRentalPrice = 180m,
                    MarketPrice = 4800m,
                    RentalCount = 19,
                    Status = GearItemStatus.Available
                },
                new GearItem
                {
                    Id = 3,
                    Name = "Рюкзак Osprey Atmos AG 65",
                    CategoryId = 3,
                    DailyRentalPrice = 220m,
                    MarketPrice = 9500m,
                    RentalCount = 8,
                    Status = GearItemStatus.Available
                },
                new GearItem
                {
                    Id = 4,
                    Name = "Пальник MSR PocketRocket 2",
                    CategoryId = 4,
                    DailyRentalPrice = 100m,
                    MarketPrice = 2400m,
                    RentalCount = 20,
                    Status = GearItemStatus.NeedsMaintenance
                }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    FullName = "John Doe",
                    Email = "john.doe@example.com",
                    PhoneNumber = "+380971234567",
                    RentalCount = 0,
                    IsBlocked = false
                },
                new Customer
                {
                    Id = 2,
                    FullName = "John Doe2",
                    Email = "john.doe2@example.com",
                    PhoneNumber = "+380971234566",
                    RentalCount = 3,
                    IsBlocked = false
                },
                new Customer
                {
                    Id = 3,
                    FullName = "John Doe3",
                    Email = "john.doe3@example.com",
                    PhoneNumber = "+380931234577",
                    RentalCount = 1,
                    IsBlocked = true
                }
            );
        }
    }
}
