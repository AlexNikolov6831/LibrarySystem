using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Domain.Interfaces
{
    public interface ILoanRepository : IRepository<Loan>
    {
        Task<Loan?> GetLoanWithBooksAsync(int id);
        Task<IEnumerable<Loan>> GetAllWithBooksAsync();
    }
}
