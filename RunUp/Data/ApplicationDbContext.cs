using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RunUp.Models;

namespace RunUp.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Race> Races { get; set; }
    public DbSet<Distance> Distances { get; set; }
    public DbSet<Registration> Registrations { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Distance>()
            .HasOne(d => d.Race)
            .WithMany(r => r.Distances)
            .HasForeignKey(d => d.RaceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Registration>()
            .HasOne(r => r.Distance)
            .WithMany(d => d.Registrations)
            .HasForeignKey(r => r.DistanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Registration>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
