using LibrarySystem.Domain.Interfaces;
using LibrarySystem.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore.Storage;

namespace LibrarySystem.Infrastructure.UOW
{
    public class UnitOfWork(
        LibrarySystemContext context,
        ILoanRepository loanRepository,
        IBookRepository bookRepository,
        ICategoryRepository categoryRepository,
        IFineRepository fineRepository,
        IMemberRepository memberRepository) : IUnitOfWork
    {
        private IDbContextTransaction? _transaction;

        public ILoanRepository LoansRepository { get; } = loanRepository;
        public IBookRepository BookRepository { get; } = bookRepository;
        public ICategoryRepository CategoryRepository { get; } = categoryRepository;
        public IFineRepository FineRepository { get; } = fineRepository;
        public IMemberRepository MemberRepository { get; } = memberRepository;

        public async Task BeginTransaction()
        {
            if (_transaction != null)
            {
                return;
            }

            _transaction = await context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransaction()
        {
            if (_transaction == null)
            {
                return;
            }

            await context.SaveChangesAsync();
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackTransaction()
        {
            if (_transaction == null)
            {
                return;
            }

            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
