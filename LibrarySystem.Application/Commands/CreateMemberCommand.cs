using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class CreateMemberCommand : IRequest<int>
    {
        public int MaxBooksAllowed { get; set; }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }
    }
}
