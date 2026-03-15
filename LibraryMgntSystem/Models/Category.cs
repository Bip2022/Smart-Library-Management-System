using System.ComponentModel.DataAnnotations;
namespace LibraryMgntSystem.Models
{
  public class Category
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required")]
    [StringLength(50, ErrorMessage = "Category name cannot exceed 50 characters")]
    public string Name { get; set; } = null!;

    [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
    public string? Description { get; set; }

    public ICollection<Book>? Books { get; set; }


  }
}