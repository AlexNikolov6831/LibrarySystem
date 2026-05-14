using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class CreateFineCommandHandler : IRequestHandler<CreateFineCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateFineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(CreateFineCommand request, CancellationToken cancellationToken)
        {
            var dbFine = new Fine
            {
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                MemberId = request.MemberId,
                IsSuccessful = false
            };

            await _unitOfWork.FineRepository.AddAsync(dbFine);
            await _unitOfWork.SaveChangesAsync();
            return dbFine.Id;
        }
    }
}
