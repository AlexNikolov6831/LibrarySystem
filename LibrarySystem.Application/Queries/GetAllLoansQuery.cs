using LibrarySystem.Application.Models.Loan;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetAllLoansQuery : IRequest<IEnumerable<LoanResponseModel>>
    {
    }
}
