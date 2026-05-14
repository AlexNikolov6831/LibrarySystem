using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class UpdateMemberCommandHandler : IRequestHandler<UpdateMemberCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateMemberCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await _unitOfWork.MemberRepository.GetByIdAsync(request.Id);
            if (member == null)
            {
                throw new Exception("Member not found");
            }

            member.MaxBooksAllowed = request.MaxBooksAllowed;
            member.IsActive = request.IsActive;
            member.Enabled = request.Enabled;

            _unitOfWork.MemberRepository.Update(member);
            await _unitOfWork.SaveChangesAsync();
            return member.Id;
        }
    }
}
