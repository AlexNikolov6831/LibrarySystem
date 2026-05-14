using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class DeleteLoanCommandHandler : IRequestHandler<DeleteLoanCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteLoanCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteLoanCommand request, CancellationToken cancellationToken)
        {
            var loan = await _unitOfWork.LoansRepository.GetByIdAsync(request.Id);
            if (loan == null)
            {
                return false;
            }

            _unitOfWork.LoansRepository.Delete(loan);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
