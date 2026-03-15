using System.ComponentModel.DataAnnotations;

namespace LibraryMgntSystem.Models
{
  public class Member
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string FullName { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Enter a valid phone number")]
    [StringLength(10, ErrorMessage = "Phone number cannot exceed 10 digits")]
    public string? PhoneNumber { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime MembershipDate { get; set; } = DateTime.Now;

    // Member Type (Student, Staff, User)
    [Required(ErrorMessage = "Please select member type")]
    public MemberType MemberType { get; set; }

    // Relationship
    public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();

    // Add this navigation property
    public ICollection<Fine> Fines { get; set; } = new List<Fine>();

    public ICollection<BookReservation> BookReservations { get; set; } = new List<BookReservation>();
  }
}