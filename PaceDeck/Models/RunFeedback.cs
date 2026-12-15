using System.ComponentModel.DataAnnotations;

namespace PaceDeck.Models;

public class RunFeedback
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public int RunId { get; set; }
    public Run? Run { get; set; }
    public int? PlannedWorkoutId { get; set; }
    public PlannedWorkout? PlannedWorkout { get; set; }

    [Range(1, 10)]
    public int PerceivedEffort { get; set; }
    [Range(1, 5)]
    public int Feeling { get; set; }
    [StringLength(1000)]
    public string? Notes { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}