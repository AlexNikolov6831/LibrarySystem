using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using LibrarySystem.Infrastructure.Persistance;

namespace LibrarySystem.Infrastructure.Repository
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        public BookRepository(LibrarySystemContext context) : base(context)
        {
        }
    }
}
