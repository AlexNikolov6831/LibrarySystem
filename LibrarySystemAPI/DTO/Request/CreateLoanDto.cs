using LibrarySystem.Application.Models.Loan;

namespace LibrarySystem.Api.DTO.Request
{
    public class CreateLoanDto
    {
        public int MemberId { get; set; }
        public List<LoanItemRequestModel> LoanItems { get; set; } = [];
    }
}
