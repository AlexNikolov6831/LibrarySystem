using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using LibrarySystem.Infrastructure.Persistance;

namespace LibrarySystem.Infrastructure.Repository
{
    public class FineRepository : Repository<Fine>, IFineRepository
    {
        public FineRepository(LibrarySystemContext context) : base(context)
        {
        }
    }
}
