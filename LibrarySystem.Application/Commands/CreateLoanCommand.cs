using LibrarySystem.Application.Models.Loan;
using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class CreateLoanCommand : IRequest<int>
    {
        public int MemberId { get; set; }
        public List<LoanItemRequestModel> LoanItems { get; set; } = new List<LoanItemRequestModel>();
    }
}
