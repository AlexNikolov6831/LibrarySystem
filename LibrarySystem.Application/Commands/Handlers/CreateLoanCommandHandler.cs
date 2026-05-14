using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class CreateLoanCommandHandler : IRequestHandler<CreateLoanCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateLoanCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<int> Handle(CreateLoanCommand request, CancellationToken cancellationToken)
        {
            if (request.LoanItems == null || !request.LoanItems.Any())
            {
                throw new ArgumentException("Loan must contain at least one item.");
            }

            if (request.MemberId <= 0)
            {
                throw new ArgumentException("Invalid member ID.");
            }

            // Transactional write: the loan header and its items must be persisted atomically.
            await _unitOfWork.BeginTransaction();
            try
            {
                var dbLoanItems = new List<LoanItem>();
                foreach (var loanItem in request.LoanItems)
                {
                    dbLoanItems.Add(new LoanItem
                    {
                        BookId = loanItem.BookId,
                        Quantity = loanItem.Quantity,
                    });
                }
                var dbLoan = new Loan
                {
                    MemberId = request.MemberId,
                    LoanItems = dbLoanItems
                };

                await _unitOfWork.LoansRepository.AddAsync(dbLoan);
                var rowsAffected = await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransaction();
                return rowsAffected;
            }
            catch
            {
                await _unitOfWork.RollbackTransaction();
                throw;
            }
        }
    }
}
