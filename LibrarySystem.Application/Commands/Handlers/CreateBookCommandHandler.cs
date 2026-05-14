using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateBookCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var dbBook = new Book
            {
                Title = request.Title,
                Author = request.Author,
                Price = request.Price,
                CategoryId = request.CategoryId
            };

            await _unitOfWork.BookRepository.AddAsync(dbBook);
            await _unitOfWork.SaveChangesAsync();
            return dbBook.Id;
        }
    }
}
