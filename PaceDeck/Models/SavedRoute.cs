using System.ComponentModel.DataAnnotations;

namespace PaceDeck.Models;

public class SavedRoute
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    public double DistanceMeters { get; set; }
    public double ElevationGainMeters { get; set; }
    public string? PointsJson { get; set; }   // [[lat,lng],...]

    public List<Run> Runs { get; set; } = [];
}