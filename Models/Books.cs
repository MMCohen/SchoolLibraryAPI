using System.ComponentModel.DataAnnotations;

namespace SchoolLibraryAPI.Models;

public class Books
{
    
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;


    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;


    [AllowedValues("Fiction", "NonFiction", "Science")]
    public string Genre { get; set; } = string.Empty;

    [Range(minimum: 1000, maximum: 2030)]
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
}
