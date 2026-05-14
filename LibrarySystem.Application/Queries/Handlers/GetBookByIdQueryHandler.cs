using LibrarySystem.Application.Models.Book;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookResponseModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetBookByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BookResponseModel> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var dbBook = await _unitOfWork.BookRepository.GetByIdAsync(request.Id);

            var result = new BookResponseModel();

            if (dbBook != null)
            {
                result.Id = dbBook.Id;
                result.Title = dbBook.Title;
                result.Author = dbBook.Author;
                result.Price = dbBook.Price;
                result.CategoryId = dbBook.CategoryId;
            }

            return result;
        }
    }
}
