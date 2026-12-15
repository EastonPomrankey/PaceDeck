using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PaceDeck.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(60)]
    public string? DisplayName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public double? HeightCm { get; set; }
    public double? WeightKg { get; set; }
    public int? MaxHeartRate { get; set; }

    public UnitSystem Units { get; set; } = UnitSystem.Imperial;
    public ExperienceLevel Experience { get; set; }
    public double WeeklyGoalMeters { get; set; }

    [StringLength(300)]
    public string? GoalDescription { get; set; }

    public SubscriptionTier Tier { get; set; }
    public DateTime? TierExpiresUtc { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}