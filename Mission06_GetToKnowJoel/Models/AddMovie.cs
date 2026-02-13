using System.ComponentModel.DataAnnotations;

namespace Mission06_GetToKnowJoel.Models;

public class AddMovie
{
    [Key]
    public int MovieId { get; set; }

    [Required]
    public string Category { get; set; } = "";

    [Required]
    public string Title { get; set; } = "";

    [Required]
    public int Year { get; set; }

    [Required]
    public string Director { get; set; } = "";

    [Required]
    public string Rating { get; set; } = "";

    // OPTIONAL fields:
    public bool? Edited { get; set; }      // nullable so it's not required

    public string? LentTo { get; set; }    // nullable so it's not required

    [MaxLength(25)]
    public string? Notes { get; set; }     // nullable so it's not required
}