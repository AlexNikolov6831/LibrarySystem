using LibrarySystem.Application.Models.Book;

namespace LibrarySystem.Application.Models.Loan
{
    public class LoanResponseModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public DateTime LoanDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<BookResponseModel> Books { get; set; } = new List<BookResponseModel>();
    }
}
