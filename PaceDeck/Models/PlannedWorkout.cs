using System.ComponentModel.DataAnnotations;

namespace PaceDeck.Models;

public class PlannedWorkout
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public int? TrainingPlanId { get; set; }
    public TrainingPlan? TrainingPlan { get; set; }

    public DateOnly Date { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = "";
    public WorkoutType Type { get; set; }
    public double? TargetDistanceMeters { get; set; }
    public int? TargetDurationSeconds { get; set; }
    [StringLength(1000)]
    public string? Description { get; set; }

    public int? CompletedRunId { get; set; }
    public Run? CompletedRun { get; set; }
}