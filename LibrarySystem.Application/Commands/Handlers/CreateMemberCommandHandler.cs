using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class CreateMemberCommandHandler : IRequestHandler<CreateMemberCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateMemberCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
        {
            var dbMember = new Member
            {
                MaxBooksAllowed = request.MaxBooksAllowed,
                IsActive = request.IsActive,
                Enabled = request.Enabled
            };

            await _unitOfWork.MemberRepository.AddAsync(dbMember);
            await _unitOfWork.SaveChangesAsync();
            return dbMember.Id;
        }
    }
}
