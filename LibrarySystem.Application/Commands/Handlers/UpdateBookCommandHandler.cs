using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Commands.Handlers
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateBookCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _unitOfWork.BookRepository.GetByIdAsync(request.Id);
            if (book == null)
            {
                throw new Exception("Book not found");
            }

            book.Title = request.Title;
            book.Author = request.Author;
            book.Price = request.Price;
            book.CategoryId = request.CategoryId;

            _unitOfWork.BookRepository.Update(book);
            await _unitOfWork.SaveChangesAsync();
            return book.Id;
        }
    }
}
