using System.ComponentModel.DataAnnotations;

namespace Mission06_GetToKnowJoel.Models;

// This model represents a row in the "Categories" table.
// Movies reference this table via CategoryId (foreign key) instead of storing the category name directly.
// This keeps data normalized — if a category name changes, it only needs to update in one place.
public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    public string CategoryName { get; set; } = "";
}