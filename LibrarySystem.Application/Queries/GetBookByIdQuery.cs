using LibrarySystem.Application.Models.Book;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetBookByIdQuery(int id) : IRequest<BookResponseModel>
    {
        public int Id { get; set; } = id;
    }
}
