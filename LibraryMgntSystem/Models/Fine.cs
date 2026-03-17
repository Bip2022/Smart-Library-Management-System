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
                // Use ActualReturnDate if returned, otherwise today
                DateTime effectiveReturnDate = BookIssue.ActualReturnDate ?? DateTime.Today;
                int overdueDays = (effectiveReturnDate.Date - BookIssue.ReturnDate.Date).Days;

                return overdueDays > 0 ? overdueDays * 5 : 0;

            }
        }
    }
}