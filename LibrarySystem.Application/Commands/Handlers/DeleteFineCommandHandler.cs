using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class DeleteFineCommandHandler : IRequestHandler<DeleteFineCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteFineCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteFineCommand request, CancellationToken cancellationToken)
        {
            var fine = await _unitOfWork.FineRepository.GetByIdAsync(request.Id);
            if (fine == null)
            {
                return false;
            }

            _unitOfWork.FineRepository.Delete(fine);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
