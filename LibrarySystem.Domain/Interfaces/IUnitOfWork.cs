namespace LibrarySystem.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        ILoanRepository LoansRepository { get; }
        IBookRepository BookRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        IFineRepository FineRepository { get; }
        IMemberRepository MemberRepository { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransaction();
        Task CommitTransaction();
        Task RollbackTransaction();
    }
}
