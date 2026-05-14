using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class DeleteLoanCommand(int id) : IRequest<bool>
    {
        public int Id { get; set; } = id;
    }
}
