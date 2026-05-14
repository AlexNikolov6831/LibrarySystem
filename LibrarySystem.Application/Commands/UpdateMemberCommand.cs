using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class UpdateMemberCommand : IRequest<int>
    {
        public int Id { get; set; }
        public int MaxBooksAllowed { get; set; }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }
    }
}
