using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryMgntSystem.Models
{
  public class Fine
  {
    [Key]
    public int Id { get; set; }

    [ForeignKey("Member")]
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    [ForeignKey("BookIssue")]
    public int BookIssueId { get; set; }
    public BookIssue BookIssue { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; } // Overdue fine amount

    public bool Paid { get; set; } = false; // True if paid
        // Optional helper (not stored in DB)
    [NotMapped]
    public decimal CalculatedFine
    {
        get
        {
            if (BookIssue == null) return 0;
            var overdueDays = (DateTime.Now - BookIssue.ReturnDate).Days;
            if (overdueDays > 0)
                return overdueDays * 5; // e.g., 5 units per day
            return 0;
        }
    }
  }
}