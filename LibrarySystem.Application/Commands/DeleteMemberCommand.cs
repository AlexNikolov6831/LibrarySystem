using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class DeleteMemberCommand(int id) : IRequest<bool>
    {
        public int Id { get; set; } = id;
    }
}
