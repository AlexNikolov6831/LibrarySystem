using LibrarySystem.Application.Models.Member;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetMemberByIdQueryHandler : IRequestHandler<GetMemberByIdQuery, MemberResponseModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetMemberByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MemberResponseModel> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
        {
            var dbMember = await _unitOfWork.MemberRepository.GetByIdAsync(request.Id);

            var result = new MemberResponseModel();

            if (dbMember != null)
            {
                result.Id = dbMember.Id;
                result.MaxBooksAllowed = dbMember.MaxBooksAllowed;
                result.TotalDue = dbMember.TotalDue;
                result.IsActive = dbMember.IsActive;
                result.Enabled = dbMember.Enabled;
            }

            return result;
        }
    }
}
