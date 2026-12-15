using System.ComponentModel.DataAnnotations;

namespace PaceDeck.Models;

public class Run
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "Run";
    public DateTime StartedAtUtc { get; set; }
    public double DistanceMeters { get; set; }
    public int DurationSeconds { get; set; }
    public double ElevationGainMeters { get; set; }
    public int? AvgHeartRate { get; set; }
    public int? MaxHeartRate { get; set; }
    public int? AvgCadence { get; set; }
    public int? Calories { get; set; }
    public WorkoutType Type { get; set; }
    public RunSource Source { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
    public string? RoutePointsJson { get; set; }   // GPS track [[lat,lng],...]

    public int? ShoeId { get; set; }
    public Shoe? Shoe { get; set; }
    public int? SavedRouteId { get; set; }
    public SavedRoute? SavedRoute { get; set; }
}