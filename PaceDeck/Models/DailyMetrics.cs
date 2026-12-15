namespace PaceDeck.Models;

public class DailyMetric
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public DateOnly Date { get; set; }
    public int? RestingHeartRate { get; set; }
    public int? SleepMinutes { get; set; }
    public int? HrvMs { get; set; }
    public double? WeightKg { get; set; }
    public int? Steps { get; set; }
}