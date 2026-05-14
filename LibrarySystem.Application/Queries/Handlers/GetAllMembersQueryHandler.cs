using LibrarySystem.Application.Models.Member;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetAllMembersQueryHandler : IRequestHandler<GetAllMembersQuery, IEnumerable<MemberResponseModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllMembersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MemberResponseModel>> Handle(GetAllMembersQuery request, CancellationToken cancellationToken)
        {
            var dbMembers = await _unitOfWork.MemberRepository.GetAllAsync();

            return dbMembers.Select(m => new MemberResponseModel
            {
                Id = m.Id,
                MaxBooksAllowed = m.MaxBooksAllowed,
                TotalDue = m.TotalDue,
                IsActive = m.IsActive,
                Enabled = m.Enabled
            });
        }
    }
}
