using LibrarySystem.Application.Models.Book;
using LibrarySystem.Application.Models.Loan;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetAllLoansQueryHandler : IRequestHandler<GetAllLoansQuery, IEnumerable<LoanResponseModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllLoansQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<LoanResponseModel>> Handle(GetAllLoansQuery request, CancellationToken cancellationToken)
        {
            var dbLoans = await _unitOfWork.LoansRepository.GetAllWithBooksAsync();

            return dbLoans.Select(l => new LoanResponseModel
            {
                Id = l.Id,
                MemberId = l.MemberId,
                TotalAmount = l.TotalPrice,
                Books = l.LoanItems.Select(li => new BookResponseModel
                {
                    Id = li.Book.Id,
                    Title = li.Book.Title,
                    Price = li.Book.Price
                }).ToList()
            });
        }
    }
}
