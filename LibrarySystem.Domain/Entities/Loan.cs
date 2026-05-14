namespace LibrarySystem.Domain.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public decimal TotalPrice { get { return LoanItems.Sum(x => x.Quantity * x.UnitPrice); } }

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public ICollection<LoanItem> LoanItems { get; set; } = new HashSet<LoanItem>();
    }
}
