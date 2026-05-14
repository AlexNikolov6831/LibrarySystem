using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistance
{
    public class LibrarySystemContext : DbContext
    {
        public LibrarySystemContext(DbContextOptions<LibrarySystemContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanItem> LoanItems { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Member> Members { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId);

            modelBuilder.Entity<LoanItem>()
                .HasKey(x => new { x.LoanId, x.BookId });

            modelBuilder.Entity<LoanItem>()
                .HasOne(x => x.Loan)
                .WithMany(x => x.LoanItems)
                .HasForeignKey(x => x.LoanId);

            modelBuilder.Entity<LoanItem>()
                .HasOne(x => x.Book)
                .WithMany(x => x.LoanItems)
                .HasForeignKey(x => x.BookId);

            modelBuilder.Entity<Loan>()
                .HasOne(x => x.Member)
                .WithMany(x => x.MemberLoans)
                .HasForeignKey(x => x.MemberId);

            modelBuilder.Entity<Fine>()
                .HasOne(x => x.Member)
                .WithMany(x => x.Fines)
                .HasForeignKey(x => x.MemberId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
