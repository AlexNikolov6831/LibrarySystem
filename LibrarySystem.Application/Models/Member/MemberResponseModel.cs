namespace LibrarySystem.Application.Models.Member
{
    public class MemberResponseModel
    {
        public int Id { get; set; }
        public int MaxBooksAllowed { get; set; }
        public decimal TotalDue { get; set; }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }
    }
}
