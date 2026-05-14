using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class DeleteBookCommand(int id) : IRequest<bool>
    {
        public int Id { get; set; } = id;
    }
}
