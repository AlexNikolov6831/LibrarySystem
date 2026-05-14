using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class CreateBookCommand : IRequest<int>
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
