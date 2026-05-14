using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class UpdateFineCommandHandler : IRequestHandler<UpdateFineCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateFineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(UpdateFineCommand request, CancellationToken cancellationToken)
        {
            var fine = await _unitOfWork.FineRepository.GetByIdAsync(request.Id);
            if (fine == null)
            {
                throw new Exception("Fine not found");
            }

            fine.Amount = request.Amount;
            fine.IsSuccessful = request.IsSuccessful;
            fine.PaymentMethod = request.PaymentMethod;
            fine.MemberId = request.MemberId;

            _unitOfWork.FineRepository.Update(fine);
            await _unitOfWork.SaveChangesAsync();
            return fine.Id;
        }
    }
}
