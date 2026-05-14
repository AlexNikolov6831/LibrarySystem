using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using LibrarySystem.Infrastructure.Persistance;

namespace LibrarySystem.Infrastructure.Repository
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        public MemberRepository(LibrarySystemContext context) : base(context)
        {
        }
    }
}
