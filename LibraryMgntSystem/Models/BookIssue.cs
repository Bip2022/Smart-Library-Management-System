
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryMgntSystem.Models
{
    public class BookIssue
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book is required")]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public Book? Book { get; set; }

        [Required(ErrorMessage = "Member is required")]
        public int MemberId { get; set; }

        [ForeignKey("MemberId")]
        public Member? Member { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }

        public bool IsReturned { get; set; } = false;

        public DateTime? ActualReturnDate { get; set; } // Actual return date, null if not returned

        // Add this navigation property for Fine
        public ICollection<Fine> Fines { get; set; } = new List<Fine>();
    }
}