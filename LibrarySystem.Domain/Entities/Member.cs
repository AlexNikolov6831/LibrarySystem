namespace LibrarySystem.Domain.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public int MaxBooksAllowed { get; set; }
        public decimal TotalDue { get { return MemberLoans.Sum(o => o.TotalPrice); } }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }

        public ICollection<Loan> MemberLoans { get; set; } = [];
        public ICollection<Fine> Fines { get; set; } = [];
    }
}
