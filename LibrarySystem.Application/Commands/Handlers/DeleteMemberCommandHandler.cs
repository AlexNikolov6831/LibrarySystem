using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class DeleteMemberCommandHandler : IRequestHandler<DeleteMemberCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteMemberCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await _unitOfWork.MemberRepository.GetByIdAsync(request.Id);
            if (member == null)
            {
                return false;
            }

            _unitOfWork.MemberRepository.Delete(member);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
