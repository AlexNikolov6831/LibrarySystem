using LibrarySystem.Application.Models.Book;
using LibrarySystem.Application.Models.Loan;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetLoanByIdQueryHandler : IRequestHandler<GetLoanByIdQuery, LoanResponseModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetLoanByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<LoanResponseModel> Handle(GetLoanByIdQuery request, CancellationToken cancellationToken)
        {
            var dbLoan = await _unitOfWork.LoansRepository.GetLoanWithBooksAsync(request.Id);

            var result = new LoanResponseModel();

            if (dbLoan != null)
            {
                result.Id = dbLoan.Id;
                result.MemberId = dbLoan.MemberId;
                result.TotalAmount = dbLoan.TotalPrice;
                result.Books = dbLoan.LoanItems.Select(li => new BookResponseModel
                {
                    Id = li.Book.Id,
                    Title = li.Book.Title,
                    Price = li.Book.Price
                }).ToList();
            }

            return result;
        }
    }
}
