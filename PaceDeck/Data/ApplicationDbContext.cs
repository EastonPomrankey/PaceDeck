using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PaceDeck.Models;

namespace PaceDeck.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Run> Runs => Set<Run>();
    public DbSet<Shoe> Shoes => Set<Shoe>();
    public DbSet<SavedRoute> SavedRoutes => Set<SavedRoute>();
    public DbSet<TrainingPlan> TrainingPlans => Set<TrainingPlan>();
    public DbSet<PlannedWorkout> PlannedWorkouts => Set<PlannedWorkout>();
    public DbSet<RunFeedback> RunFeedback => Set<RunFeedback>();
    public DbSet<DailyMetric> DailyMetrics => Set<DailyMetric>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Run>(e =>
        {
            e.HasIndex(r => new { r.UserId, r.StartedAtUtc });
            e.HasOne(r => r.Shoe).WithMany(s => s.Runs)
                .HasForeignKey(r => r.ShoeId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(r => r.SavedRoute).WithMany(s => s.Runs)
                .HasForeignKey(r => r.SavedRouteId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<PlannedWorkout>(e =>
        {
            e.HasIndex(w => new { w.UserId, w.Date });
            e.HasOne(w => w.CompletedRun).WithMany()
                .HasForeignKey(w => w.CompletedRunId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<RunFeedback>(e =>
        {
            e.HasOne(f => f.PlannedWorkout).WithMany()
                .HasForeignKey(f => f.PlannedWorkoutId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<DailyMetric>()
            .HasIndex(d => new { d.UserId, d.Date }).IsUnique();
    }
}