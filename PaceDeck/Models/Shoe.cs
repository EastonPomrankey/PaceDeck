using System.ComponentModel.DataAnnotations;

namespace PaceDeck.Models;

public class Shoe
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = "";
    public bool Retired { get; set; }

    public List<Run> Runs { get; set; } = [];
}