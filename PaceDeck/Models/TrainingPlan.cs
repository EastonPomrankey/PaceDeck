using System.ComponentModel.DataAnnotations;

namespace PaceDeck.Models;

public class TrainingPlan
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [StringLength(300)]
    public string? Goal { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public PlanSource Source { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public List<PlannedWorkout> Workouts { get; set; } = [];
}