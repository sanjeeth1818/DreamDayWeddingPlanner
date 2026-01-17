using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DreamDayWeddingPlanner.Models;

namespace DreamDayWeddingPlanner.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Wedding> Weddings { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceAttribute> ServiceAttributes { get; set; }
        public DbSet<Checklist> Checklists { get; set; }
        public DbSet<GuestList> GuestLists { get; set; }
        public DbSet<TimelineEvent> TimelineEvents { get; set; }
        public DbSet<PlannerWedding> PlannerWeddings { get; set; }
public DbSet<PlannerChecklist> PlannerChecklists { get; set; }
public DbSet<PlannerGuestList> PlannerGuestLists { get; set; }
public DbSet<PlannerTimelineEvent> PlannerTimelineEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure ASP.NET Identity table names
            modelBuilder.Entity<User>(b =>
            {
                b.ToTable("AspNetUsers");
                
                // Configure the relationship between User and Wedding
                b.HasMany(u => u.Weddings)
                 .WithOne(w => w.Couple)
                 .HasForeignKey(w => w.CoupleId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<IdentityRole>(b =>
            {
                b.ToTable("AspNetRoles");
            });

            modelBuilder.Entity<IdentityUserClaim<string>>(b =>
            {
                b.ToTable("AspNetUserClaims");
            });

            modelBuilder.Entity<IdentityUserRole<string>>(b =>
            {
                b.ToTable("AspNetUserRoles");
            });

            modelBuilder.Entity<IdentityUserLogin<string>>(b =>
            {
                b.ToTable("AspNetUserLogins");
            });

            modelBuilder.Entity<IdentityRoleClaim<string>>(b =>
            {
                b.ToTable("AspNetRoleClaims");
            });

            modelBuilder.Entity<IdentityUserToken<string>>(b =>
            {
                b.ToTable("AspNetUserTokens");
            });

            // Seed admin user
            var adminUser = new User
            {
                Id = "1",
                UserName = "admin@dreamday.com",
                Email = "admin@dreamday.com",
                EmailConfirmed = true,
                Role = "Admin",
                Name = "System Administrator",
                CreatedAt = System.DateTime.UtcNow
            };

            var passwordHasher = new PasswordHasher<User>();
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

            modelBuilder.Entity<User>().HasData(adminUser);

            // Seed vendor categories
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Name = "Grand Ballroom",
                    Type = "Venue",
                    Price = 5000.00m,
                    IsAvailable = true,
                    VendorId = "1",
                    CreatedAt = System.DateTime.UtcNow
                },
                new Service
                {
                    Id = 2,
                    Name = "Premium Catering Package",
                    Type = "Catering",
                    Price = 75.00m,
                    IsAvailable = true,
                    VendorId = "1",
                    CreatedAt = System.DateTime.UtcNow
                },
                new Service
                {
                    Id = 3,
                    Name = "Professional Photography",
                    Type = "Photography",
                    Price = 2000.00m,
                    IsAvailable = true,
                    VendorId = "1",
                    CreatedAt = System.DateTime.UtcNow
                }
            );

            // Seed service attributes
            modelBuilder.Entity<ServiceAttribute>().HasData(
                new ServiceAttribute
                {
                    Id = 1,
                    Name = "Capacity",
                    Value = "300",
                    ServiceId = 1
                },
                new ServiceAttribute
                {
                    Id = 2,
                    Name = "Parking",
                    Value = "Available",
                    ServiceId = 1
                },
                new ServiceAttribute
                {
                    Id = 3,
                    Name = "Menu Type",
                    Value = "Buffet",
                    ServiceId = 2
                },
                new ServiceAttribute
                {
                    Id = 4,
                    Name = "Hours",
                    Value = "8",
                    ServiceId = 3
                }
            );
        }
    }
} 