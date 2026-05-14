using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class DeleteFineCommand(int id) : IRequest<bool>
    {
        public int Id { get; set; } = id;
    }
}
