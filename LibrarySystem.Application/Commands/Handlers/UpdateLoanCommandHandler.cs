using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class UpdateLoanCommandHandler : IRequestHandler<UpdateLoanCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateLoanCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<int> Handle(UpdateLoanCommand request, CancellationToken cancellationToken)
        {
            var loan = await _unitOfWork.LoansRepository.GetLoanWithBooksAsync(request.Id);
            if (loan == null)
            {
                throw new Exception("Loan not found");
            }
            loan.MemberId = request.MemberId;
            loan.LoanItems = request.LoanItems.Select(li => new Domain.Entities.LoanItem
            {
                BookId = li.BookId,
                Quantity = li.Quantity
            }).ToList();
            _unitOfWork.LoansRepository.Update(loan);
            await _unitOfWork.SaveChangesAsync();
            return loan.Id;
        }
    }
}
