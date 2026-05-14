using LibrarySystem.Application.Models.Member;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetAllMembersQuery : IRequest<IEnumerable<MemberResponseModel>>
    {
    }
}
