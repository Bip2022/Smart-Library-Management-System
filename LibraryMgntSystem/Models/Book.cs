using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LibraryMgntSystem.Models
{
  public class Book
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Book title is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Title must be between 2 to 100 characters long")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Author name is required")]
    [StringLength(80, ErrorMessage = "Author name cannot exceed 80 characters")]
    public string Author { get; set; } = null!;

    [Required(ErrorMessage = "Number of copies is required")]
    [Range(1, 5, ErrorMessage = "Copies must be between 1 and 5")]
    public int Copies { get; set; }

    [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters")]
    public string? Description { get; set; }

    [Required]
    public bool Available { get; set; } = true;

    //Foregin key for Category
    public int CategoryId { get; set; }
    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }


    // One-to-many relationship
    public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
    public ICollection<BookReservation> BookReservations { get; set; } = new List<BookReservation>();
  }
}