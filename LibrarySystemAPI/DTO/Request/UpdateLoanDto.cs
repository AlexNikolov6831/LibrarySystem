using LibrarySystem.Application.Models.Loan;

namespace LibrarySystem.Api.DTO.Request
{
    public class UpdateLoanDto
    {
        public int MemberId { get; set; }
        public List<LoanItemRequestModel> LoanItems { get; set; } = [];
    }
}
