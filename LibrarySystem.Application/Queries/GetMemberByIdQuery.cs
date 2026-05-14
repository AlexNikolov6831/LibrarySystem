using LibrarySystem.Application.Models.Member;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetMemberByIdQuery(int id) : IRequest<MemberResponseModel>
    {
        public int Id { get; set; } = id;
    }
}
