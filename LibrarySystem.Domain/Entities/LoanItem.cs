namespace LibrarySystem.Domain.Entities
{
    public class LoanItem
    {
        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal UnitPrice { get { return Book.Price; } }
    }
}
