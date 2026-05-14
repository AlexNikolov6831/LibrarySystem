using LibrarySystem.Application.Models.Book;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetAllBooksQuery : IRequest<IEnumerable<BookResponseModel>>
    {
    }
}
