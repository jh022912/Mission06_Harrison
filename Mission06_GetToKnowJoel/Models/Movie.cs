using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_GetToKnowJoel.Models;

// This model represents a single row in the "Movies" table in the database.
// Each property maps to a column. Data annotations control validation and relationships.
public class Movie
{
    // Primary key — auto-incremented unique ID for each movie
    [Key]
    public int MovieId { get; set; }

    // Foreign key — links this movie to a row in the Categories table
    [Required]
    [ForeignKey("Category")]
    public int CategoryId { get; set; }

    // Navigation property — lets you access the related Category object (e.g., movie.Category.CategoryName)
    // EF Core uses this with .Include() to load the category data in a single query
    public Category? Category { get; set; }

    // Required fields — the form won't submit without these
    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = "";

    // Range ensures the year is at least 1888 (first movie ever made)
    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, 9999, ErrorMessage = "Year must be 1888 or later (the year the first movie was made).")]
    public int Year { get; set; }

    // Optional fields — nullable types (string? and int?) allow these to be left blank
    public string? Director { get; set; }

    public string? Rating { get; set; }

    // Stored as int in SQLite: 1 = Yes, 0 = No
    [Required(ErrorMessage = "Please indicate if this movie has been edited.")]
    public int Edited { get; set; }

    public string? LentTo { get; set; }

    // Stored as int in SQLite: 1 = Yes, 0 = No
    [Required(ErrorMessage = "Please indicate if this movie has been copied to Plex.")]
    public int CopiedToPlex { get; set; }

    [MaxLength(25)]
    public string? Notes { get; set; }
}