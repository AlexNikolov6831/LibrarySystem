using LibrarySystem.Application.Models.Loan;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetLoanByIdQuery(int id) : IRequest<LoanResponseModel>
    {
        public int Id { get; set; } = id;
    }
}
