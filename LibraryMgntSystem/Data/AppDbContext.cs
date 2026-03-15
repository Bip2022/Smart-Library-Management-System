using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Models;

namespace LibraryMgntSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        // Tables in database
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Member> Members { get; set; }

        public DbSet<BookIssue> BookIssues { get; set; } = null!;
        public DbSet<BookReservation> BookReservations { get; set; }
        public DbSet<Fine> Fines { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------------------------
            // Book -> Category (Many-to-One)
            // ---------------------------
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // optional: delete category doesn't delete books

            // ---------------------------
            // Member -> BookIssue (One-to-Many)
            // ---------------------------
            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.Member)
                .WithMany(m => m.BookIssues)
                .HasForeignKey(bi => bi.MemberId)
                .OnDelete(DeleteBehavior.Restrict); // Member delete गर्दा issue history delete नहोस्

            // Book -> BookIssue (One-to-Many)
            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.Book)
                .WithMany(b => b.BookIssues)
                .HasForeignKey(bi => bi.BookId)
                .OnDelete(DeleteBehavior.Restrict); // Book delete गर्दा issue history delete नहोस्

            // ---------------------------
            // Fine → Member (no cascade)
            // ---------------------------
            modelBuilder.Entity<Fine>()
                .HasOne(f => f.Member)
                .WithMany(m => m.Fines)
                .HasForeignKey(f => f.MemberId)
                .OnDelete(DeleteBehavior.Restrict); // prevents multiple cascade paths

            // Fine → BookIssue (cascade allowed)
            modelBuilder.Entity<Fine>()
                .HasOne(f => f.BookIssue)
                .WithMany(bi => bi.Fines)
                .HasForeignKey(f => f.BookIssueId)
                .OnDelete(DeleteBehavior.Restrict); // BookIssue delete हुँदा fines delete

            // ---------------------------
            // BookReservation → Member
            // ---------------------------
            modelBuilder.Entity<BookReservation>()
                .HasOne(br => br.Member)
                .WithMany(m => m.BookReservations)
                .HasForeignKey(br => br.MemberId)
                .OnDelete(DeleteBehavior.Restrict); // Member delete गर्दा reservation delete नहोस्

            // BookReservation → Book
            modelBuilder.Entity<BookReservation>()
                .HasOne(br => br.Book)
                .WithMany(b => b.BookReservations)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Restrict); // Book delete गर्दा reservation delete नहोस्
        }
    }
}