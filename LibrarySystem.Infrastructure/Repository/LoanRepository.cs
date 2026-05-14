using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using LibrarySystem.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repository
{
    public class LoanRepository : Repository<Loan>, ILoanRepository
    {
        public LoanRepository(LibrarySystemContext context) : base(context)
        {
        }

        public async Task<Loan?> GetLoanWithBooksAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.LoanItems)
                    .ThenInclude(li => li.Book)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Loan>> GetAllWithBooksAsync()
        {
            return await _context.Loans
                .Include(l => l.LoanItems)
                    .ThenInclude(li => li.Book)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
