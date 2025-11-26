using Microsoft.EntityFrameworkCore;
using SubscriptionSystem.Domain.Models;

namespace SubscriptionSystem.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Service> Services { get; set; }
    public DbSet<Subscriber> Subscribers { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>()
            .HasMany(s => s.Subscribers)
            .WithOne(u => u.Service)
            .HasForeignKey(u => u.ServiceId);

        modelBuilder.Entity<Service>()
            .HasMany(s => s.Subscriptions)
            .WithOne(sub => sub.Service)
            .HasForeignKey(sub => sub.ServiceId);

        modelBuilder.Entity<Subscriber>()
            .HasMany(u => u.Subscriptions)
            .WithOne(sub => sub.Subscriber)
            .HasForeignKey(sub => sub.SubscriberId);

        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                ServiceId = 1,
                Name = "Music Streaming",
                Description = "Unlimited music streaming",
                IsActive = true,
                
            },
            new Service
            {
                ServiceId = 2,
                Name = "Fitness Coaching",
                Description = "Your go-to platform to keep fit",
                IsActive = true
            }
        );

        modelBuilder.Entity<Subscriber>().HasData(
            new Subscriber
            {
               SubscriberId = 1,
               ServiceId = 1,
               Username = "Peace",
               PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234567890"),
               PhoneNumber = "09876543216"
            },

            new Subscriber
            { 
                SubscriberId = 2,
                ServiceId = 2,
                Username = "Peace",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234567890"),
                PhoneNumber = "09876543216"

            },

            new Subscriber
            {
                SubscriberId = 3,
                ServiceId = 1,
                Username = "Peter",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234567890"),
                PhoneNumber = "09876543276"
            }

        );
    }
}
