using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryMgntSystem.Models
{
    public class BookReservation
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Book")]
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        [ForeignKey("Member")]
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        [Required]
        public DateTime ReserveDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Reserved"; // Reserved / Cancelled / Completed
    }
}