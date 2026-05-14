using LibrarySystem.Application.Models.Book;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, IEnumerable<BookResponseModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllBooksQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BookResponseModel>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var dbBooks = await _unitOfWork.BookRepository.GetAllAsync();

            return dbBooks.Select(b => new BookResponseModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                CategoryId = b.CategoryId
            });
        }
    }
}
